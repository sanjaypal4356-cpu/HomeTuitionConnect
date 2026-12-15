// Home Tuition Connect Client-Side Scripts

document.addEventListener('DOMContentLoaded', function () {
    // 1. Dynamic Role Switcher for Registration Page
    const roleSelect = document.getElementById('roleSelect');
    const parentFields = document.getElementById('parentFieldsSection');
    const teacherFields = document.getElementById('teacherFieldsSection');

    function updateRoleVisibility() {
        if (!roleSelect || !parentFields || !teacherFields) return;

        const selectedRole = roleSelect.value;
        if (selectedRole === 'Teacher') {
            parentFields.style.display = 'none';
            teacherFields.style.display = 'block';
            toggleRequiredFields(parentFields, false);
            toggleRequiredFields(teacherFields, true);
        } else {
            // Default: Parent
            parentFields.style.display = 'block';
            teacherFields.style.display = 'none';
            toggleRequiredFields(parentFields, true);
            toggleRequiredFields(teacherFields, false);
        }
    }

    function toggleRequiredFields(container, isRequired) {
        if (!container) return;
        const inputs = container.querySelectorAll('input, select, textarea');
        inputs.forEach(input => {
            if (isRequired) {
                input.removeAttribute('disabled');
            } else {
                input.setAttribute('disabled', 'disabled');
            }
        });
    }

    if (roleSelect) {
        roleSelect.addEventListener('change', updateRoleVisibility);
        // Initial setup on load
        updateRoleVisibility();
    }

    // 2. Auto-dismiss alerts after 5 seconds
    const alerts = document.querySelectorAll('.alert-dismissible');
    alerts.forEach(function (alert) {
        setTimeout(function () {
            const bsAlert = bootstrap.Alert.getOrCreateInstance(alert);
            if (bsAlert) {
                bsAlert.close();
            }
        }, 5000);
    });
});
