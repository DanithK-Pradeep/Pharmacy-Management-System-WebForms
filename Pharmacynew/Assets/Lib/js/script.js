// Toggle Menu (future mobile use)
function toggleMenu() {
  const nav = document.querySelector('nav ul');
  nav.classList.toggle('active');
}

// Simulated search (you can expand this)
function searchProduct() {
  const input = document.getElementById('searchInput').value;
  if (input.trim() === "") {
    alert("Please enter a product name.");
  } else {
    alert("Searching for: " + input);
  }
}

// Dynamic footer year
document.addEventListener('DOMContentLoaded', () => {
  const year = new Date().getFullYear();
  const footer = document.querySelector('footer p:last-child');
  if (footer) {
    footer.innerHTML = `© ${year} SPC. All rights reserved.`;
  }
});
window.addEventListener("DOMContentLoaded", () => {
    console.log("Brochure section ready!");
});

function callLoginWebService() {
    fetch('../views/Login.asmx/ValidateLogin', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json; charset=utf-8'
        },
        body: JSON.stringify({ username: "pradeep@gmail.com", password: "1234" }) // Example data
    })
    .then(response => response.json())
    .then(data => {
        alert("Web service called. Response: " + data.d);
    })
    .catch(error => {
        console.error("Error calling service:", error);
        alert("Error calling web service.");
    });
}

