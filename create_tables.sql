-- Script manual para criar as tabelas necessárias no SQL Server
-- Execute no SSMS ou ferramenta similar
CREATE DATABASE EscolaDb;
GO
USE EscolaDb;
GO

CREATE TABLE Professores (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(200) NOT NULL,
    LastImportAt DATETIME2 NULL
);

CREATE TABLE Alunos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(200) NOT NULL,
    Mensalidade DECIMAL(18,2) NOT NULL,
    DataVencimento DATE NOT NULL,
    ProfessorId INT NOT NULL,
    CONSTRAINT FK_Alunos_Professores FOREIGN KEY (ProfessorId) REFERENCES Professores(Id) ON DELETE CASCADE
);

CREATE INDEX IX_Alunos_ProfessorId ON Alunos (ProfessorId);