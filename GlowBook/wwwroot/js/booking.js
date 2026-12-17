document.addEventListener("DOMContentLoaded", () => {
    const serviceSelect = document.getElementById("ServiceId");
    const dateInput = document.getElementById("AppointmentDate");
    const timeSelect = document.getElementById("StartTime");
    const message = document.getElementById("timesMessage");

    if (!serviceSelect || !dateInput || !timeSelect || !message) {
        return;
    }

    // Stop customers choosing a date in the past (the server checks this too)
    const now = new Date();
    const pad = (n) => String(n).padStart(2, "0");
    dateInput.min = `${now.getFullYear()}-${pad(now.getMonth() + 1)}-${pad(now.getDate())}`;

    function resetTimes(text) {
        timeSelect.innerHTML = "";
        const option = document.createElement("option");
        option.value = "";
        option.textContent = text;
        timeSelect.appendChild(option);
    }

    async function loadTimes() {
        message.textContent = "";

        if (!serviceSelect.value || !dateInput.value) {
            resetTimes("-- Choose a service and date first --");
            return;
        }

        resetTimes("Loading times...");

        try {
            const url = `/Appointments/AvailableTimes?serviceId=${encodeURIComponent(serviceSelect.value)}&date=${encodeURIComponent(dateInput.value)}`;
            const response = await fetch(url);

            if (!response.ok) {
                throw new Error("Request failed");
            }

            const times = await response.json();

            if (times.length === 0) {
                resetTimes("No times available");
                message.textContent = "Nothing is available on this date. Please try another day.";
                return;
            }

            resetTimes("-- Choose a time --");
            times.forEach((time) => {
                const option = document.createElement("option");
                option.value = time;
                option.textContent = time;
                timeSelect.appendChild(option);
            });
        } catch (error) {
            resetTimes("Could not load times");
            message.textContent = "Something went wrong loading the times. Please try again.";
        }
    }

    serviceSelect.addEventListener("change", loadTimes);
    dateInput.addEventListener("change", loadTimes);

    // If the page reloads with a service and date already filled in
    // (for example after a booking error), load the times straight away
    if (serviceSelect.value && dateInput.value) {
        loadTimes();
    }
});