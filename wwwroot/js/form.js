document.addEventListener('DOMContentLoaded', function() {
    const toggleAsideBtn = document.getElementById('toggleAsideBtn');
    const asideForm = document.getElementById('asideForm');
    const closeBtn = document.querySelector('.close-btn');

    toggleAsideBtn.addEventListener('click', function() {
        asideForm.classList.add('show');
    });

    closeBtn.addEventListener('click', function() {
        asideForm.classList.remove('show');
    });

});


