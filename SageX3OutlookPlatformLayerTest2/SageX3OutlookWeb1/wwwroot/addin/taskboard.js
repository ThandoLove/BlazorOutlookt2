window.initializeTaskDragAndDrop = (dotNetHelper) => {
    const cards = document.querySelectorAll('.task-item-card');
    const columns = document.querySelectorAll('.task-col-dropzone');

    cards.forEach(card => {
        card.addEventListener('dragstart', () => {
            card.classList.add('dragging');
        });

        card.addEventListener('dragend', () => {
            card.classList.remove('dragging');
        });
    });

    columns.forEach(column => {
        column.addEventListener('dragover', e => {
            e.preventDefault(); // Necessary to allow a drop
            const draggingCard = document.querySelector('.dragging');
            column.appendChild(draggingCard);
        });

        column.addEventListener('drop', async (e) => {
            e.preventDefault();
            const cardId = document.querySelector('.dragging').getAttribute('data-id');
            const newStatus = column.getAttribute('data-status');

            // Notify Blazor that the move happened so it can update the ERP
            await dotNetHelper.invokeMethodAsync('UpdateTaskStatusFromJS', cardId, newStatus);
        });
    });
};
window.initializeTaskDragAndDrop = (dotNetHelper) => {
    const cards = document.querySelectorAll('.task-item-card');
    const columns = document.querySelectorAll('.task-col-dropzone');

    cards.forEach(card => {
        card.addEventListener('dragstart', () => {
            card.classList.add('dragging');
            // Adding a ghosting effect for better UX
            card.style.opacity = '0.5';
        });

        card.addEventListener('dragend', () => {
            card.classList.remove('dragging');
            card.style.opacity = '1';
        });
    });

    columns.forEach(column => {
        column.addEventListener('dragover', e => {
            e.preventDefault(); // Required to allow dropping
            const draggingCard = document.querySelector('.dragging');
            if (draggingCard) {
                column.appendChild(draggingCard);
            }
        });

        column.addEventListener('drop', async (e) => {
            e.preventDefault();
            const draggingCard = document.querySelector('.dragging');
            if (!draggingCard) return;

            const taskId = draggingCard.getAttribute('data-id');
            const newStatus = column.getAttribute('data-status');

            // Verification: This calls back to your C# method in EmployeeTasks.razor
            try {
                await dotNetHelper.invokeMethodAsync('UpdateTaskStatusFromJS', taskId, newStatus);
            } catch (err) {
                console.error("Blazor Interop Error:", err);
            }
        });
    });
};
