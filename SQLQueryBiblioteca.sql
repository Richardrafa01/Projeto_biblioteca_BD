CREATE TABLE Categorias (
    IdCategoria INT PRIMARY KEY IDENTITY,
    Nome VARCHAR(100) NOT NULL
);

CREATE TABLE Livros (
    IdLivro INT PRIMARY KEY IDENTITY,
    Titulo VARCHAR(150) NOT NULL,
    Autor VARCHAR(100) NOT NULL,
    AnoPublicacao INT,
    IdCategoria INT NOT NULL,
    FOREIGN KEY (IdCategoria) REFERENCES Categorias(IdCategoria),
);

        
        create login usuario2 with password='senha@123'
        create user usuario2 from login usuario2;

        exec sp_addrolemember 'DB_DATAREADER', 'usuario2';
        exec sp_addrolemember 'DB_DATAWRITER', 'usuario2';

      select*from Livros