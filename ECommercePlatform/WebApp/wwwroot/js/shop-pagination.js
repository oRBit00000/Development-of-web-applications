// Run this code when the page has fully loaded
document.addEventListener("DOMContentLoaded", function () {

    // Function to load a page of products
    function loadPage(page) {
        const form = document.getElementById("filterForm"); // Get the filter form
        const formData = new FormData(form); // Get the form values
        const params = new URLSearchParams(formData); // Turn form values into URL format
        params.append("page", page); // Add page number to the request

        // Fetch product data from the server
        fetch('/Shop/FilterAjax?' + params.toString())
            .then(response => response.text()) // Expect HTML as a response
            .then(html => {
                document.getElementById("productList").innerHTML = html; // Show products
                renderPagination(page); // Update the page buttons
            });
    }

    // Function to create page number buttons
    function renderPagination(currentPage) {
        let paginationHtml = '';
        const totalPages = parseInt(document.getElementById("TotalPages").value || 1); // How many pages

        // Create a button for each page
        for (let i = 1; i <= totalPages; i++) {
            paginationHtml += `<button class='page-btn' data-page='${i}'>${i}</button> `;
        }

        // Show the buttons
        document.getElementById("pagination").innerHTML = paginationHtml;

        // Add click event to each page button
        document.querySelectorAll(".page-btn").forEach(btn => {
            btn.addEventListener("click", function () {
                loadPage(this.dataset.page); // Load the clicked page
            });
        });
    }

    // When the filter form is submitted
    document.getElementById("filterForm").addEventListener("submit", function (e) {
        e.preventDefault(); // Stop page reload
        loadPage(1); // Always start from page 1
    });

    loadPage(1); // Load the first page on page load
});

