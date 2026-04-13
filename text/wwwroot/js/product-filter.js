function applyFilter() {
    const keyword = document.querySelector('[name="keyword"]').value;
    const category = document.querySelector('[name="category"]').value;
    const priceRange = document.querySelector('[name="priceRange"]').value;

    const params = new URLSearchParams({
        keyword,
        category,
        priceRange
    });

    fetch(`/Products/Filter?${params.toString()}`)
        .then(res => res.text())
        .then(html => {
            document.getElementById("productList").innerHTML = html;
        });
}

// gắn sự kiện
document.querySelectorAll('.filter-bar input, .filter-bar select')
    .forEach(el => {
        el.addEventListener('change', applyFilter);
    });
