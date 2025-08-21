IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'PropostaDb')
BEGIN
    CREATE DATABASE PropostaDb;
END