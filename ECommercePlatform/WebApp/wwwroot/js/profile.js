// When the form is submitted
document.getElementById("profileForm").addEventListener("submit", function (e) {
    e.preventDefault(); // Stop the page from reloading

    // Get all form data
    const formData = new FormData(e.target);
    const data = {};
    formData.forEach((value, key) => data[key] = value); // Convert to plain object

    // Send the form data to the server
    fetch('/Profile/Update', {
        method: 'POST', // Send data
        headers: { 'Content-Type': 'application/json' }, // Tell server it's JSON
        body: JSON.stringify(data) // Turn data into JSON
    })
        .then(res => res.ok ? res.json() : Promise.reject("Failed to update")) // Check if success
        .then(res => {
            // Show success message
            document.getElementById("resultMessage").innerText = "Profile updated successfully!";
        })
        .catch(err => {
            // Show error message
            document.getElementById("resultMessage").innerText = "Error updating profile.";
        });
});

