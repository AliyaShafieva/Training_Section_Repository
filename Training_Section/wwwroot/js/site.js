// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


function toggleSection(headerElement) {
    const section = headerElement.parentElement;
    section.classList.toggle('collapsed');
}




//////-------// Скрипт для контекстного меню у картинки //---------///////

const menuTrigger = document.getElementById('menuTrigger');
const contextMenu = document.getElementById('imageContextMenu');
// Функция для закрытия меню
function closeMenu() {
    if (contextMenu.style.display === 'block') {
        contextMenu.style.display = 'none';
    }
}
// Открытие меню
menuTrigger.addEventListener('click', (e) => {
    e.stopPropagation();
    const isHidden = contextMenu.style.display === 'none' || contextMenu.style.display === '';

    if (isHidden) {
        const rect = menuTrigger.getBoundingClientRect();
        contextMenu.style.display = 'block';
        contextMenu.style.top = (rect.bottom + window.scrollY + 5) + 'px';
        contextMenu.style.left = (rect.right - contextMenu.offsetWidth) + 'px';
    } else {
        closeMenu();
    }
});
// 1. Закрытие при клике в любое место
document.addEventListener('click', (e) => {
    if (!contextMenu.contains(e.target) && e.target !== menuTrigger) {
        closeMenu();
    }
});
// 2. Закрытие при скроллинге
window.addEventListener('scroll', () => {
    closeMenu();
}, true); // true важно: слушаем событие скролла на всех дочерних элементах



///----------скрипт автоматического выбора картинки------///////

window.addEventListener('DOMContentLoaded', () => {
    const res = window.screen.width + "x" + window.screen.height;
    const trainingId = document.getElementById('trainingId').value;
    const step = document.getElementById('currentStep').value;
    // Если в URL нет параметра res, то мы находимся на странице, 
    // которая еще не знает о разрешении экрана пользователя. 
    // Добавляем его в URL и перезагружаем.
    if (!window.location.search.includes('res=')) {
        window.location.href = `/InteractiveLearning/InteractiveDetails?id=${trainingId}&step=${step}&res=${res}`;
    }
});




//document.getElementById('uploadIcon').addEventListener('click', function () {
//    document.getElementById('imageInput').click();
//});
//document.getElementById('imageInput').addEventListener('change', function () {
//    const imageInput = this.files[0];
//    if (!imageInput) return;
//    // Определяем разрешение экрана (например, "1920x1080")
//    const resolution = window.screen.width + "x" + window.screen.height;
//    const formData = new FormData();
//    formData.append('image', imageInput);
//    formData.append('trainingId', document.getElementById('trainingId').value);
//    formData.append('currentStep', currentStep);
//    formData.append('resolution', resolution); // Добавляем разрешение
//    fetch(`/Admin/UploadImage`, {
//        method: 'POST',
//        body: formData
//    })
//        .then(response => response.json())
//        .then(data => {
//            if (data.imagePath) {
//                // Обновляем UI без перезагрузки
//                const img = document.getElementById('currentImage');
//                img.src = data.imagePath + "?t=" + new Date().getTime();
//                img.style.display = 'block';
//                const nameSpan = document.getElementById('imageName');
//                if (nameSpan) nameSpan.innerText = data.imageName;
//                const placeholder = document.getElementById('addPlaceholderBtn');
//                if (placeholder) placeholder.style.display = 'none';
//            } else {
//                alert("Ошибка при добавлении изображения.");
//            }
//        })
//        .catch(error => {
//            console.error('Ошибка при загрузке:', error);
//        });
//});

document.getElementById('uploadIcon').addEventListener('click', function () {
    // Устанавливаем разрешение текущего экрана перед нажатием
    document.getElementById('imageInput').dataset.targetRes = window.screen.width + "x" + window.screen.height;
    document.getElementById('imageInput').click();
    closeMenu(); // Закрываем контекстное меню
});
document.getElementById('imageInput').addEventListener('change', function () {
    const imageInput = this.files[0];
    if (!imageInput) return;
    // Берем целевое разрешение, которое мы записали в dataset выше
    const resolution = this.dataset.targetRes || (window.screen.width + "x" + window.screen.height);

    const formData = new FormData();
    formData.append('image', imageInput);
    formData.append('trainingId', document.getElementById('trainingId').value);
    formData.append('currentStep', document.getElementById('currentStep').value);
    formData.append('resolution', resolution);
    fetch(`/Admin/UploadImage`, {
        method: 'POST',
        body: formData
    })
        .then(response => response.json())
        .then(data => {
            if (data.imagePath) {
                // 1. Скрываем кнопку
                const btn = document.getElementById('addPlaceholderBtn');
                if (btn) btn.style.display = 'none';
                // 2. Показываем картинку и обновляем путь
                const img = document.getElementById('currentImage');
                if (img) {
                    img.src = data.imagePath + "?t=" + new Date().getTime();
                    img.style.display = 'block';
                }

                // 3. Обновляем имя
                const nameSpan = document.getElementById('imageName');
                if (nameSpan) nameSpan.innerText = data.imageName;
            } else {
                alert("Ошибка при добавлении изображения.");
            }
        })
        .catch(error => {
            console.error('Ошибка при загрузке:', error);
        });
});
// Переключение списка разрешений
document.getElementById('resolutionToggle').onclick = function (e) {
    e.stopPropagation();
    const list = document.getElementById('resolutionList');
    list.style.display = list.style.display === 'none' ? 'block' : 'none';
};
// Функция для кнопки "+" в списке разрешений
function triggerUpload(res) {
    const input = document.getElementById('imageInput');
    input.dataset.targetRes = res; 
    input.click();
}

//// Кнопка замены основной картинки (текущее разрешение)
//document.getElementById('uploadIcon').addEventListener('click', function () {
//    const input = document.getElementById('imageInput');
//    input.dataset.targetRes = window.screen.width + "x" + window.screen.height;
//    input.click();
//});
//// ЕДИНЫЙ обработчик выбора файла
//document.getElementById('imageInput').addEventListener('change', function () {
//    const imageInput = this.files[0];
//    if (!imageInput) return;
//    // Берем разрешение из того, что установил триггер (стандарт или кнопка "+")
//    const res = this.dataset.targetRes || (window.screen.width + "x" + window.screen.height);
    
//    const formData = new FormData();
//    formData.append('image', imageInput);
//    formData.append('trainingId', document.getElementById('trainingId').value);
//    formData.append('currentStep', document.getElementById('currentStep').value);
//    formData.append('resolution', res);
//    fetch(`/Admin/UploadImage`, {
//        method: 'POST',
//        body: formData
//    })
//    .then(response => response.json())
//    .then(data => {
//        if (data.imagePath) {
//            // ВАША ВАЖНАЯ ЧАСТЬ: обновляем UI без перезагрузки
//            const img = document.getElementById('currentImage');
//            img.src = data.imagePath + "?t=" + new Date().getTime();
//            img.style.display = 'block';
            
//            const nameSpan = document.getElementById('imageName');
//            if (nameSpan) nameSpan.innerText = data.imageName;
            
//            const placeholder = document.getElementById('addPlaceholderBtn');
//            if (placeholder) placeholder.style.display = 'none';
//            // Очищаем, чтобы не приклеилось к следующему клику
//            document.getElementById('imageInput').dataset.targetRes = "";
//        } else {
//            alert("Ошибка при добавлении изображения.");
//        }
//    })
//    .catch(error => {
//        console.error('Ошибка при загрузке:', error);
//    });
//});