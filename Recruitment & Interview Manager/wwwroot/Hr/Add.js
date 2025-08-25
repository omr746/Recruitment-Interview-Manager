document.addEventListener("DOMContentLoaded", () => {
    // ✅ Show username in header
    const username = localStorage.getItem("userName") || "HR User";
    document.getElementById("userNameSpan").textContent = username;

    // ✅ Logout
    const logoutBtn = document.getElementById("logoutBtn");
    if (logoutBtn) {
        logoutBtn.addEventListener("click", () => {
            localStorage.clear();
            window.location.href = "/login/login.html";
        });
    }
});
document.getElementById("jobForm").addEventListener("submit", async function (e) {
    e.preventDefault();
    let today = new Date().toISOString().split("T")[0]; 
    document.getElementById("deadline").setAttribute("min", today);
    const jobData = {
        title: document.getElementById("title").value,
        description: document.getElementById("description").value,
        location: document.getElementById("location").value,
        deadline: document.getElementById("deadline").value,
        company: document.getElementById("company").value,
        createdAt: new Date().toISOString(),
        hrId: "123"   // ✅ fixed
    };

    const token = localStorage.getItem("token");

    try {
        const response = await fetch("http://localhost:5256/api/Job/Add", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${token}`
            },
            body: JSON.stringify(jobData)
        });

        if (response.ok) {
            document.getElementById("responseMessage").innerText = "Job added successfully ✅";
            // redirect after 1 second
            setTimeout(() => {
                window.location.href = "jobs.html"; // change to your jobs list page
            }, 1000);
        } else {
            const result = await response.json();
            document.getElementById("responseMessage").innerText = result.message || "Failed to add job ❌";
        }
    } catch (error) {
        console.error("Error:", error);
        document.getElementById("responseMessage").innerText = "Something went wrong!";
    }
});
