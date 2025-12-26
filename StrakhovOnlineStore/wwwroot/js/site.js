// Функция для обновления счетчика корзины
async function updateCartCount() {
    try {
        const response = await fetch('/Cart/Index');
        if (response.ok) {
            const text = await response.text();
            const parser = new DOMParser();
            const doc = parser.parseFromString(text, 'text/html');
            const cartItems = doc.querySelectorAll('.cart-item');
            const count = cartItems.length;
            const cartCountElement = document.getElementById('cartCount');
            if (cartCountElement) {
                cartCountElement.textContent = count;
                cartCountElement.style.display = count > 0 ? 'block' : 'none';
            }
        }
    } catch (error) {
        console.error('Ошибка при обновлении счетчика корзины:', error);
    }
}

// Обновление счетчика при загрузке страницы
document.addEventListener('DOMContentLoaded', function() {
    updateCartCount();
});
