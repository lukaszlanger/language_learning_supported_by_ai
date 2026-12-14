# Language Learning Platform supported by AI 🎓

### 🌍 **About the Application**

Language Learning Supported by AI is an innovative language learning platform powered by artificial intelligence. Using intelligent algorithms, the application enhances learning through content generation, translations, and dynamic quizzes.
### The application was programmed as part of a Master's thesis.

It adapts to your skill level and preferences, offering:

🎯 Quiz generation tailored to your skills  
📖 Flashcard creation to aid vocabulary memorization  
🔍 Automated translations and explanations of difficult phrases  
📝 Personalized content based on chosen difficulty level

### 🚀 **Technology Stack**

The application is built using cutting-edge technologies to ensure performance and user convenience.

🖥️ **Backend**  
- C# / .NET 8
- Entity Framework Core 8
- OpenAI API (model used in project gpt-4o-mini)

📱 **Frontend**  
- Angular 19
- Ionic 8

### 🖼️ **Screenshots**  
<img src="https://raw.githubusercontent.com/lukaszlanger/language_learning_supported_by_ai/refs/heads/main/screenshots/boththemes.png" width="80%">
<img src="https://raw.githubusercontent.com/lukaszlanger/language_learning_supported_by_ai/refs/heads/main/screenshots/quiz.jpg" width="80%">
<img src="https://raw.githubusercontent.com/lukaszlanger/language_learning_supported_by_ai/refs/heads/main/screenshots/flashcard.jpg" width="80%">

### 📌 **Future Development**
I plan to further improve the application, including:

🌟 Expanding quizzes with new question formats  
🆕 Adding new functions  
📊 Better user progress analysis and statistics

### 💡 Have an idea for a feature? I’d love to hear your suggestions! 🚀

### ⚙️ **Local Setup**

**Prerequisites:** .NET 8 SDK, SQL Server Express (`localhost\SQLEXPRESS`), Node.js + npm, and an OpenAI API key.

**1. Configure secrets (never put them in `appsettings.json`)**

Secrets are stored with [.NET user-secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets), which live outside the repository:

```powershell
cd backend/LanguageLearningAI.API
dotnet user-secrets set "OpenAI:ApiKey" "<your-openai-api-key>"
dotnet user-secrets set "Jwt:Key" "<random string, at least 32 characters>"
```

A strong JWT key can be generated with (PowerShell 7+):

```powershell
[Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(64))
```

When deploying, provide the same values as environment variables (`OpenAI__ApiKey`, `Jwt__Key`) or via a secret store such as Azure Key Vault. The API refuses to start if `Jwt:Key` is missing.

**2. Run the backend**

```powershell
cd backend
dotnet ef database update --project LanguageLearningAI.Service --startup-project LanguageLearningAI.API
dotnet run --project LanguageLearningAI.API --launch-profile api
```

The API listens on `http://localhost:5046`; Swagger is available at `/swagger` in Development.

**3. Run the frontend**

```powershell
cd frontend
npm ci
npx ionic serve
```

All endpoints except `POST /api/auth/register` and `POST /api/auth/login` require the JWT returned by login (`Authorization: Bearer <token>`).

### 📄 **License**

Copyright © 2024 Łukasz Langer. All rights reserved. See [LICENSE](LICENSE).
