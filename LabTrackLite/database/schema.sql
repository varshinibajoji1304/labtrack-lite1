-- LabTrackLite Database Schema

-- Create database
CREATE DATABASE LabTrackLite;
\c LabTrackLite;

-- Create users table
CREATE TABLE Users (
    Id SERIAL PRIMARY KEY,
    Username VARCHAR(50) UNIQUE NOT NULL,
    PasswordHash TEXT NOT NULL,
    Role VARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Engineer', 'Technician')),
    CreatedAt TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- Create assets table
CREATE TABLE Assets (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Category VARCHAR(50) NOT NULL,
    Location VARCHAR(100) NOT NULL,
    QrCode VARCHAR(100) UNIQUE NOT NULL,
    CreatedAt TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- Create tickets table
CREATE TABLE Tickets (
    Id SERIAL PRIMARY KEY,
    Title VARCHAR(200) NOT NULL,
    Description TEXT NOT NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'Open' CHECK (Status IN ('Open', 'In Progress', 'Resolved', 'Closed')),
    CreatedByUserId INTEGER NOT NULL REFERENCES Users(Id),
    CreatedAt TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP WITH TIME ZONE
);

-- Create comments table
CREATE TABLE Comments (
    Id SERIAL PRIMARY KEY,
    Content TEXT NOT NULL,
    TicketId INTEGER NOT NULL REFERENCES Tickets(Id) ON DELETE CASCADE,
    CreatedByUserId INTEGER NOT NULL REFERENCES Users(Id),
    CreatedAt TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- Create indexes for performance
CREATE INDEX idx_users_username ON Users(Username);
CREATE INDEX idx_assets_qrcode ON Assets(QrCode);
CREATE INDEX idx_assets_category ON Assets(Category);
CREATE INDEX idx_assets_location ON Assets(Location);
CREATE INDEX idx_tickets_status ON Tickets(Status);
CREATE INDEX idx_tickets_created_by ON Tickets(CreatedByUserId);
CREATE INDEX idx_comments_ticket_id ON Comments(TicketId);

-- Insert sample data
INSERT INTO Users (Username, PasswordHash, Role) VALUES
('admin', '$2a$11$example.hash.for.admin', 'Admin'),
('engineer1', '$2a$11$example.hash.for.engineer', 'Engineer'),
('technician1', '$2a$11$example.hash.for.technician', 'Technician');

INSERT INTO Assets (Name, Category, Location, QrCode) VALUES
('Microscope Alpha', 'Equipment', 'Chemistry Lab', 'QR001'),
('Centrifuge Beta', 'Equipment', 'Biology Lab', 'QR002'),
('Spectrometer Gamma', 'Equipment', 'Physics Lab', 'QR003'),
('Computer Workstation', 'IT', 'Main Office', 'QR004');

INSERT INTO Tickets (Title, Description, Status, CreatedByUserId) VALUES
('Microscope calibration needed', 'The microscope in chemistry lab needs calibration', 'Open', 2),
('Centrifuge maintenance', 'Scheduled maintenance for centrifuge', 'In Progress', 2),
('Software update required', 'Update software on workstation', 'Resolved', 3);
