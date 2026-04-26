# 🧠 MindBridge

**An AI-powered mental health companion that helps young people track their emotions, talk safely, and connect to real support when needed.**

## ⚠️ Important Disclaimer

MindBridge is NOT a replacement for professional mental health care. If you are in distress, please seek help from a qualified professional or contact your local crisis support service.

---

## 🏗️ Architecture

```
[ React Frontend (Next.js) ]
        ↓
[ C# .NET 8 Web API ]
        ↓
 ┌───────────────────────────┐
 │  Services Layer           │
 │  - OpenAI Service         │
 │  - Distress Detection     │
 │  - Auth (JWT)             │
 └───────────────────────────┘
        ↓
[ PostgreSQL Database ]
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)
- [PostgreSQL](https://www.postgresql.org/download/)
- [OpenAI API Key](https://platform.openai.com/api-keys)

### Backend Setup (C# .NET API)

1. **Navigate to the backend:**
   ```bash
   cd MindBridge.API
   ```

2. **Update configuration:**
   Edit `appsettings.json`:
   - Set your PostgreSQL connection string
   - Set your OpenAI API key
   - Change the JWT secret key

3. **Run database migrations:**
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

4. **Start the API:**
   ```bash
   dotnet run
   ```
   API runs at `https://localhost:5001` with Swagger at `/swagger`

### Frontend Setup (React/Next.js)

1. **Navigate to the frontend:**
   ```bash
   cd mindbridge-frontend
   ```

2. **Install dependencies:**
   ```bash
   npm install
   ```

3. **Create `.env.local`:**
   ```env
   NEXT_PUBLIC_API_URL=https://localhost:5001/api
   ```

4. **Start the dev server:**
   ```bash
   npm run dev
   ```
   App runs at `http://localhost:3000`

---

## 🔧 API Endpoints

### Auth
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register new user |
| POST | `/api/auth/login` | Login & get JWT token |

### Chat
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/chat/send` | Send message to AI |
| GET | `/api/chat/history` | Get chat history |

### Mood
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/mood` | Log a mood entry |
| GET | `/api/mood` | Get mood entries |
| GET | `/api/mood/stats` | Get mood statistics |

All Chat and Mood endpoints require JWT authentication via Bearer token.

---

## 🎯 Key Features

- 💬 AI-powered emotional support chat (OpenAI)
- 😊 Daily mood tracking with visual trends
- 🚨 Distress detection with automatic safety responses
- 🔐 JWT authentication (cross-device login)
- 📊 Mood analytics dashboard
- 📱 Responsive design (mobile + desktop)

---

## 🗄️ Database Schema

### Users
| Column | Type | Description |
|--------|------|-------------|
| Id | UUID | Primary key |
| Name | VARCHAR(100) | User's name |
| Email | VARCHAR(255) | Unique email |
| PasswordHash | TEXT | BCrypt hash |
| CreatedAt | TIMESTAMP | Registration date |

### MoodEntries
| Column | Type | Description |
|--------|------|-------------|
| Id | UUID | Primary key |
| UserId | UUID | FK → Users |
| Mood | INT (1-5) | Mood rating |
| Label | VARCHAR(50) | Mood label |
| Emoji | VARCHAR(10) | Mood emoji |
| Note | VARCHAR(500) | Optional note |
| Date | TIMESTAMP | Entry date |

### ChatMessages
| Column | Type | Description |
|--------|------|-------------|
| Id | UUID | Primary key |
| UserId | UUID | FK → Users |
| Message | TEXT | User message |
| Response | TEXT | AI response |
| IsDistress | BOOLEAN | Distress flag |
| Timestamp | TIMESTAMP | Message time |

---

## 🔐 Security

- Passwords hashed with BCrypt
- JWT tokens for stateless authentication
- CORS configured for frontend origin
- Distress detection overrides AI responses with safety resources

---

*Built with ❤️ for mental health awareness*