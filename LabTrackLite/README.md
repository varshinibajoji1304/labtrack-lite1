# LabTrack Lite

A lightweight web application for managing lab assets and reporting issues.

## Features

- **Role-Based Access Control**: Admin, Engineer, and Technician roles with different permissions
- **Asset Management**: CRUD operations for lab assets with QR code support
- **Ticket System**: Create, update, and track maintenance tickets with status transitions
- **Chatbot**: Natural language queries for assets and tickets
- **Responsive UI**: Accessible design following WCAG 2.2 AA guidelines
- **JWT Authentication**: Secure API endpoints with token-based authentication

## Tech Stack

### Backend
- ASP.NET Core Minimal APIs
- Entity Framework Core with PostgreSQL
- JWT Authentication
- BCrypt password hashing

### Frontend
- React with Vite
- Responsive CSS
- Axios for API calls

### Database
- PostgreSQL with normalized schema
- Performance indexes

## Project Structure

```
LabTrackLite/
├── backend/
│   └── LabTrack.Api/
│       ├── Models/
│       ├── Data/
│       ├── Services/
│       ├── Program.cs
│       ├── appsettings.json
│       └── LabTrack.Api.csproj
├── frontend/
│   └── labtrack-ui/
│       ├── src/
│       │   ├── components/
│       │   ├── services/
│       │   ├── App.jsx
│       │   └── main.jsx
│       ├── public/
│       ├── package.json
│       └── vite.config.js
├── database/
│   └── schema.sql
└── README.md
```

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- Node.js 18+
- PostgreSQL 13+
- npm or yarn

### Backend Setup

1. Navigate to the backend directory:
   ```bash
   cd LabTrackLite/backend/LabTrack.Api
   ```

2. Install dependencies:
   ```bash
   dotnet restore
   ```

3. Set up the database:
   - Create a PostgreSQL database named `LabTrackLite`
   - Run the schema.sql file to create tables and indexes
   - Update the connection string in `appsettings.json`

4. Configure JWT settings in `appsettings.json`:
   ```json
   {
     "Jwt": {
       "Key": "your-secret-key-here",
       "Issuer": "LabTrackLite",
       "Audience": "LabTrackLite"
     },
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=LabTrackLite;Username=your-username;Password=your-password"
     }
   }
   ```

5. Run the backend:
   ```bash
   dotnet run
   ```

The API will be available at `http://localhost:5000`.

### Frontend Setup

1. Navigate to the frontend directory:
   ```bash
   cd LabTrackLite/frontend/labtrack-ui
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Start the development server:
   ```bash
   npm run dev
   ```

The frontend will be available at `http://localhost:5173`.

## Demo Accounts

- **Admin**: username: `admin`, password: `admin123`
- **Engineer**: username: `engineer1`, password: `eng123`
- **Technician**: username: `technician1`, password: `tech123`

## API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - Register new user (Admin only)

### Assets
- `GET /api/assets` - Get paginated assets
- `GET /api/assets/{id}` - Get asset by ID
- `POST /api/assets` - Create new asset
- `PUT /api/assets/{id}` - Update asset
- `DELETE /api/assets/{id}` - Delete asset (Admin only)

### Tickets
- `GET /api/tickets` - Get paginated tickets
- `GET /api/tickets/{id}` - Get ticket by ID
- `POST /api/tickets` - Create new ticket
- `PUT /api/tickets/{id}` - Update ticket
- `DELETE /api/tickets/{id}` - Delete ticket (Admin only)

### Comments
- `GET /api/tickets/{ticketId}/comments` - Get comments for a ticket
- `POST /api/tickets/{ticketId}/comments` - Add comment to ticket

### Chatbot
- `POST /api/chatbot/query` - Query system with natural language

## Security Features

- JWT token-based authentication
- Password hashing with BCrypt
- Role-based authorization
- CORS configuration
- Input validation
- OWASP Top 10 protections

## Accessibility

- WCAG 2.2 AA compliance
- ARIA labels and roles
- Keyboard navigation support
- High contrast colors
- Responsive design

## Performance

- Database indexes for optimal queries
- Pagination for large datasets
- Optimized Entity Framework queries
- Efficient React rendering

## Development

### Running Tests

```bash
# Backend tests
cd LabTrackLite/backend/LabTrack.Api
dotnet test

# Frontend tests (if implemented)
cd LabTrackLite/frontend/labtrack-ui
npm test
```

### Building for Production

```bash
# Backend
cd LabTrackLite/backend/LabTrack.Api
dotnet publish -c Release

# Frontend
cd LabTrackLite/frontend/labtrack-ui
npm run build
```

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is licensed under the MIT License.
