/**
 * 1. DEFINE GLOBAL BRIDGE (sageInterop)
 * This allows your Blazor app inside the Iframe to request data from Outlook.
 */
window.sageInterop = {
    // GET SENDER: Used for automatic detection of the contact
    getSenderInfo: function () {
        return new Promise((resolve) => {
            const item = Office?.context?.mailbox?.item;
            if (!item || !item.from) {
                // Fallback for local browser testing outside Outlook
                resolve({ email: "test@example.com", name: "Test User" });
                return;
            }
            resolve({
                email: item.from.emailAddress,
                name: item.from.displayName
            });
        });
    },

    // GET SUBJECT: Used for cross-referencing or logging
    getEmailSubject: function () {
        return new Promise((resolve) => {
            const item = Office?.context?.mailbox?.item;
            if (!item) {
                resolve("Standalone Mode (No Outlook)");
                return;
            }

            // Handle Read Mode (string) vs Compose Mode (object with getAsync)
            if (typeof item.subject === "string") {
                resolve(item.subject || "No Subject");
            } else if (item.subject && item.subject.getAsync) {
                item.subject.getAsync((result) => {
                    resolve(result.value || "No Subject");
                });
            } else {
                resolve("Unknown Subject State");
            }
        });
    }
};

/**
 * 2. OFFICE INITIALIZATION & AUTOMATIC DETECTION
 */
Office.onReady((info) => {
    console.log("Office Add-in Ready");

    // --- CRITICAL FOR AUTOMATIC DETECTION ---
    // This reloads the page whenever you click a different email in your inbox.
    Office.context.mailbox.addHandlerAsync(Office.EventType.ItemChanged, () => {
        window.location.reload();
    });

    // Optional: Attach manual button if you have one in your HTML
    const btn = document.getElementById("btnSend");
    if (btn) {
        btn.onclick = sendEmail;
    }
});

/**
 * 3. EMAIL PROCESSING LOGIC (The "Send/Process" button logic)
 */
async function sendEmail() {
    const item = Office.context.mailbox.item;
    if (!item) return;

    item.body.getAsync(Office.CoercionType.Text, async (result) => {
        if (result.status !== Office.AsyncResultStatus.Succeeded) {
            console.error("Failed to get body:", result.error.message);
            return;
        }

        const emailData = {
            subject: typeof item.subject === "string" ? item.subject : "Subject needs getAsync",
            body: result.value,
            from: item.from ? item.from.emailAddress : "Unknown/Draft",
            toRecipients: Array.isArray(item.to) ? item.to.map(r => r.emailAddress) : [],
            conversationId: item.conversationId
        };

        try {
            const response = await fetch("https://yourserver/api/email/process", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(emailData)
            });
            console.log("Server response:", await response.text());
        } catch (error) {
            console.error("Network error:", error);
        }
    });
}

/**
 * 4. IFRAME POSTMESSAGE LISTENER
 */
window.addEventListener("message", (event) => {
    // Processes requests coming from Blazor's window.parent.postMessage
    if (event.data.type === "GET_SUBJECT") {
        window.sageInterop.getEmailSubject().then(subject => {
            event.source.postMessage({ type: "REPLY_SUBJECT", value: subject }, event.origin);
        });
    }
}, false);

/**
 * 5. BLAZOR IFRAME BRIDGE
 * These lines allow the Blazor app inside the iframe to call the 
 * parent window functions directly.
 */
window.getSenderInfo = () => window.sageInterop.getSenderInfo();
window.getEmailSubject = () => window.sageInterop.getEmailSubject();

