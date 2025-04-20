# dm365new

Сервис показа списка новостей компании с возможностью поиска
Используется стек: Vue 3 + Vite для фронтенда и .NET 8 для серверной части (моки).

## 🚀 Как запустить проект
</br>

## 🧩 Требования
- **Node.js**: Рекомендуется последняя LTS-версия.
- **npm** 
- **.NET 8 SDK**

## ⚙️ Установка и запуск


### 1. Установка зависимостей для клиентской части
Перейдите в папку с клиентской частью  `cd dm365news.client` и выполните:
```bash
npm install
```


### 2. Запуск серверной части
```bash
cd ../dm365news.Server
dotnet run 
```
### 3. Запуск клиентской части (frontend)
Если VITE не запустился в отдельном терминале, выполните:
```bash
cd ../dm365news.client
npm run dev
```

### 3. Открытие проекта в браузере
Клиентская часть будет доступна по адресу, указанному в консоли, обычно это 

```bash
http://localhost:60432
```
А API-сервер — на:
```bash
https://localhost:7123
```

## Структура проекта 

```bash
dm365news/
├── dm365news.client/   # Клиентская часть на Vue 3 + Vite
└── dm365news.Server/   # Серверная часть на .NET с мок-данными
```

## 📦 Используемые технологии

- **Vue 3 (Composition API)**![Vue](https://img.shields.io/badge/Vue.js-3.x-brightgreen?logo=vue.js&logoColor=white)

- **Vite** ![Vite](https://img.shields.io/badge/Vite-^4.x-blueviolet?logo=vite&logoColor=white)

- **.NET 8** ![.NET](https://img.shields.io/badge/.NET-8.0-purple?logo=dotnet&logoColor=white)

- **CORS + Static Files**

- **ESLint + Prettier**
</br>
  
  ![ESLint](https://img.shields.io/badge/ESLint-enabled-blue?logo=eslint&logoColor=white)


  ![Prettier](https://img.shields.io/badge/Prettier-code_style-ff69b4?logo=prettier&logoColor=white)

### 📄 Примечания

Изображения находятся в dm365news.Server/wwwroot/images/mocks и доступны через URL:
https://localhost:7123/images/mocks/example.jpg

Все мок-данные подключаются через /api/Mock.

### Возможности 

- **Поиск по новостям**
- **Фильтрация по типу**
- **Динамическая отрисовка из JSON**
