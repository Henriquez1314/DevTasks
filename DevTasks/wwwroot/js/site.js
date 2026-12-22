/* ==========================================================================
   DevTasks · JavaScript puro (sin frameworks)
   ========================================================================== */

(function () {
    "use strict";

    const sidebar = document.getElementById("sidebar");
    const overlay = document.getElementById("sidebarOverlay");
    const menuToggle = document.getElementById("menuToggle");
    const sidebarClose = document.getElementById("sidebarClose");

    function setSidebar(open) {
        if (!sidebar || !overlay || !menuToggle) return;
        sidebar.classList.toggle("open", open);
        overlay.classList.toggle("visible", open);
        menuToggle.setAttribute("aria-expanded", String(open));
    }

    if (menuToggle) menuToggle.addEventListener("click", () => setSidebar(!sidebar.classList.contains("open")));
    if (sidebarClose) sidebarClose.addEventListener("click", () => setSidebar(false));
    if (overlay) overlay.addEventListener("click", () => setSidebar(false));

    document.addEventListener("keydown", (event) => {
        if (event.key === "Escape") setSidebar(false);
    });

    document.querySelectorAll(".sidebar-nav .nav-link").forEach((link) => {
        link.addEventListener("click", () => {
            if (window.innerWidth <= 1024) setSidebar(false);
        });
    });

    /* --- Mensajes flash y toasts --- */
    function showToast(message, type) {
        const container = document.getElementById("toastContainer");
        if (!container) return;

        const toast = document.createElement("div");
        toast.className = "toast" + (type ? " " + type : "");
        toast.textContent = message;
        container.appendChild(toast);

        window.setTimeout(() => toast.remove(), 4200);
    }
    window.devTasksToast = showToast;

    document.querySelectorAll("[data-auto-dismiss]").forEach((alert) => {
        window.setTimeout(() => alert.remove(), 5500);
    });

    document.querySelectorAll(".alert-close").forEach((button) => {
        button.addEventListener("click", () => button.closest(".alert")?.remove());
    });

    /* --- Confirmación de eliminación --- */
    document.querySelectorAll("[data-confirm]").forEach((element) => {
        element.addEventListener("click", (event) => {
            const message = element.getAttribute("data-confirm");
            if (!window.confirm(message)) {
                event.preventDefault();
            }
        });
    });

    /* --- Cambio rápido de estado desde la tabla de tareas (fetch + antiforgery) --- */
    const tokenInput = document.querySelector("#antiforgeryForm input[name='__RequestVerificationToken']");

    document.querySelectorAll(".status-select").forEach((select) => {
        let lastValue = select.value;

        select.addEventListener("change", async () => {
            const id = Number(select.dataset.taskId);
            const status = Number(select.value);

            try {
                const response = await fetch("/Tasks/ChangeStatus", {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json",
                        "RequestVerificationToken": tokenInput ? tokenInput.value : ""
                    },
                    body: JSON.stringify({ id: id, status: status })
                });

                const data = await response.json();
                if (!response.ok || !data.success) {
                    throw new Error(data.message || "No se pudo actualizar el estado.");
                }

                select.dataset.status = data.label;
                lastValue = select.value;
                showToast("Estado actualizado a " + data.label + ".", "success");
            } catch (error) {
                select.value = lastValue;
                showToast(error.message, "error");
            }
        });
    });

    /* --- Validación del lado del cliente en formularios --- */
    document.querySelectorAll("form[data-validate-task]").forEach((form) => {
        form.addEventListener("submit", (event) => {
            const dueDateInput = form.querySelector("input[name='DueDate']");
            if (!dueDateInput || !dueDateInput.value) return;

            const dueDate = new Date(dueDateInput.value + "T00:00:00");
            const today = new Date();
            today.setHours(0, 0, 0, 0);

            if (form.dataset.isCreate === "true" && dueDate < today) {
                event.preventDefault();
                dueDateInput.setCustomValidity("La fecha límite no puede ser anterior a hoy.");
                dueDateInput.reportValidity();
                dueDateInput.addEventListener("input", () => dueDateInput.setCustomValidity(""), { once: true });
                return;
            }

            dueDateInput.setCustomValidity("");
        });
    });

    document.querySelectorAll("form[data-validate]").forEach((form) => {
        form.addEventListener("invalid", (event) => {
            showToast(event.target.validationMessage || "Revise los campos obligatorios.", "error");
        }, true);
    });

    /* --- Resaltar navegación activa según el controlador --- */
    const activeController = document.body.dataset.activeController;
    if (activeController) {
        document.querySelectorAll(".sidebar-nav .nav-link").forEach((link) => {
            if (link.dataset.nav === activeController) link.classList.add("active");
        });
    }
})();
