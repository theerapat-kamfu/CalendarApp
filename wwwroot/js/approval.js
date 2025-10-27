document.addEventListener("DOMContentLoaded", () => {
    const buttons = document.querySelectorAll(".approval-btn");

    buttons.forEach(btn => {
        btn.addEventListener("click", async (event) => {
            const eventId = btn.dataset.eventId;
            const newStatus = btn.dataset.status;

            const response = await axios.post("/Approval/UpdateApprovalStatus", {
                event_id: eventId,
                new_status: newStatus
            });

            if (response.data.success) {
                Swal.fire({
                    icon: "success",
                    title: "Updated!",
                    text: "Status has been updated.",
                    timer: 1500,
                    showConfirmButton: false
                });
                setTimeout(() => location.reload(), 1500);
            } else {
                Swal.fire({
                    icon: "error",
                    title: "Failed!",
                    text: response.data.message,
                });
            }
        });
    });
});
