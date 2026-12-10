
-- =============================================
-- BANCO DE DADOS - MUSICHUB
-- =============================================
CREATE DATABASE MusicHub_2DT
GO

USE MusicHub_2DT;
GO

-- =============================================
-- 1) TABELA PLANO
-- =============================================

CREATE TABLE Plano (
    IdPlano INT PRIMARY KEY,
    Nome VARCHAR(50) NOT NULL UNIQUE,

    CONSTRAINT CK_Plano_Identidade CHECK (
        (IdPlano = 0 AND Nome = 'Free')
        OR
        (IdPlano = 1 AND Nome = 'Premium')
    )
);

INSERT INTO Plano (IdPlano, Nome)
VALUES
(0, 'Free'),
(1, 'Premium');

-- =============================================
-- 2) TABELA USUARIO
-- =============================================

CREATE TABLE Usuario (
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(120) NOT NULL,
    Email VARCHAR(180) NOT NULL UNIQUE,
    Senha VARCHAR(255) NOT NULL,
    DataNascimento DATE NOT NULL,

    -- 0 = Usuario comum
    -- 1 = Artista
    -- 2 = Administrador
    NivelAcesso TINYINT NOT NULL DEFAULT 0,

    -- 0 = Free
    -- 1 = Premium
    IdPlano INT NOT NULL DEFAULT 0,

    Biografia VARCHAR(500) NULL,
    FotoUrl VARCHAR(500) NULL,
    Ativo BIT NOT NULL DEFAULT 1,
    DataCadastro DATETIME2 NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT CK_Usuario_NivelAcesso
        CHECK (NivelAcesso IN (0, 1, 2)),

    CONSTRAINT FK_Usuario_Plano
        FOREIGN KEY (IdPlano)
        REFERENCES Plano(IdPlano)
);

-- =============================================
-- 3) TABELA GENERO
-- =============================================

CREATE TABLE Genero (
    IdGenero INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(80) NOT NULL UNIQUE
);

-- =============================================
-- 4) TABELA ALBUM (Criada antes de Musica)
-- =============================================

CREATE TABLE Album (
    IdAlbum INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario INT NOT NULL,
    Nome VARCHAR(150) NOT NULL,
    Descricao VARCHAR(500) NULL,
    CapaUrl VARCHAR(500) NULL,
    DataLancamento DATE NULL,

    CONSTRAINT FK_Album_Usuario
        FOREIGN KEY (IdUsuario)
        REFERENCES Usuario(IdUsuario),

    CONSTRAINT UQ_Album_IdAlbum_IdUsuario
    UNIQUE (IdAlbum, IdUsuario)
);

-- =============================================
-- 5) TABELA MUSICA
-- =============================================

CREATE TABLE Musica (
    IdMusica INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario INT NOT NULL,
    IdGenero INT NOT NULL,
    IdAlbum INT NULL,
    Titulo VARCHAR(150) NOT NULL,
    DuracaoSegundos INT NOT NULL,
    NumeroFaixa INT NULL,
    ArquivoAudioUrl VARCHAR(500) NOT NULL,
    CapaUrl VARCHAR(500) NULL,
    DataPublicacao DATETIME2 NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT CK_Musica_Duracao
        CHECK (DuracaoSegundos > 0),

    CONSTRAINT CK_Musica_NumeroFaixa
        CHECK (NumeroFaixa IS NULL OR NumeroFaixa > 0),

    CONSTRAINT FK_Musica_Usuario
        FOREIGN KEY (IdUsuario)
        REFERENCES Usuario(IdUsuario),

    CONSTRAINT FK_Musica_Genero
        FOREIGN KEY (IdGenero)
        REFERENCES Genero(IdGenero),

    CONSTRAINT FK_Musica_Album_Usuario
        FOREIGN KEY (IdAlbum, IdUsuario)
        REFERENCES Album(IdAlbum, IdUsuario)
);

-- =============================================
-- IMPEDIR NUMEROS DE FAIXA REPETIDOS NO ALBUM
-- =============================================

CREATE UNIQUE INDEX UQ_Musica_Album_NumeroFaixa
ON Musica (IdAlbum, NumeroFaixa)
WHERE IdAlbum IS NOT NULL
  AND NumeroFaixa IS NOT NULL;
GO

-- =============================================
-- 6) TABELA PLAYLIST
-- =============================================

CREATE TABLE Playlist (
    IdPlaylist INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario INT NOT NULL,
    Nome VARCHAR(150) NOT NULL,
    Descricao VARCHAR(500) NULL,
    CapaUrl VARCHAR(500) NULL,
    DataCriacao DATETIME2 NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Publica BIT NOT NULL DEFAULT 0,

    CONSTRAINT FK_Playlist_Usuario
        FOREIGN KEY (IdUsuario)
        REFERENCES Usuario(IdUsuario)
);

-- =============================================
-- TABELA PLAYLISTMUSICA - Tabela intermediaria
-- =============================================

CREATE TABLE PlaylistMusica (
    IdPlaylistMusica INT IDENTITY(1,1) PRIMARY KEY,
    IdPlaylist INT NOT NULL,
    IdMusica INT NOT NULL,
    DataAdicao DATETIME2 NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Ordem INT NOT NULL,

    CONSTRAINT FK_PlaylistMusica_Playlist
        FOREIGN KEY (IdPlaylist) REFERENCES Playlist(IdPlaylist),

    CONSTRAINT FK_PlaylistMusica_Musica
        FOREIGN KEY (IdMusica) REFERENCES Musica(IdMusica),

    CONSTRAINT UQ_PlaylistMusica
        UNIQUE (IdPlaylist, IdMusica),

    CONSTRAINT UQ_PlaylistMusica_Ordem
        UNIQUE (IdPlaylist, Ordem),

    CONSTRAINT CK_PlaylistMusica_Ordem
        CHECK (Ordem > 0)
);

-- =============================================
-- 7) INSERT - USUARIOS
-- =============================================

INSERT INTO Usuario
(Nome, Email, Senha, DataNascimento, NivelAcesso, IdPlano)
VALUES
('Davi Nogueira', 'davi@music.com', 'senha123', '2008-10-03', 2, 0),
('Vinicius Atanasio', 'vinicius@music.com', 'senha123', '1990-08-23', 2, 0),
('Kayne West', 'kayne@email.com', 'senha123', '1998-03-15', 1, 1),
('Matue', 'matue@email.com', 'senha123', '2000-11-07', 1, 1),
('Travis Scott', 'travis@email.com', 'senha123', '1999-01-19', 1, 1),
('Ana', 'ana@email.com', 'senha123', '2002-06-25', 0, 0),
('Pedro', 'pedro@email.com', 'senha123', '2001-09-14', 0, 1),
('Julia', 'julia@email.com', 'senha123', '2003-02-28', 0, 0),
('Lucas', 'lucas@email.com', 'senha123', '2000-12-10', 0, 1),
('Fernanda', 'fernanda@email.com', 'senha123', '2004-04-17', 0, 0);

-- =============================================
-- 8) INSERT - GENEROS
-- =============================================

INSERT INTO Genero (Nome)
VALUES
('Sertanejo'),
('Funk'),
('Pop'),
('Eletronica'),
('MPB'),
('Forr�'),
('Trap');

-- =============================================
-- 9) INSERT - ALBUNS (Inseridos antes das musicas)
-- =============================================

INSERT INTO Album (IdUsuario, Nome)
VALUES
(
    (SELECT IdUsuario FROM Usuario WHERE Email = 'travis@email.com'),
    'Astroworld' -- Gerar� IdAlbum = 1
),
(
    (SELECT IdUsuario FROM Usuario WHERE Email = 'matue@email.com'),
    'Maquina do Tempo' -- Gerar� IdAlbum = 2
),
(
    (SELECT IdUsuario FROM Usuario WHERE Email = 'kayne@email.com'),
    'Graduation' -- Gerar� IdAlbum = 3
);

-- =============================================
-- 10) INSERT - MUSICAS
-- =============================================

INSERT INTO Musica
(IdUsuario, IdGenero, IdAlbum, Titulo, DuracaoSegundos,
 NumeroFaixa, ArquivoAudioUrl, CapaUrl)
VALUES

-- SINGLES
(3, 1, NULL, 'Musica Sertaneja', 210, NULL,
 'https://exemplo.com/musica1.mp3', 'https://exemplo.com/capa1.jpg'),

(3, 3, NULL, 'Musica Pop', 185, NULL,
 'https://exemplo.com/musica2.mp3', 'https://exemplo.com/capa2.jpg'),

(3, 5, NULL, 'Musica MPB', 240, NULL,
 'https://exemplo.com/musica3.mp3', 'https://exemplo.com/capa3.jpg'),

-- ASTROWORLD
(5, 7, 1, 'STARGAZING', 270, 1,
 'https://exemplo.com/stargazing.mp3', 'https://exemplo.com/astroworld.jpg'),

(5, 7, 1, 'SICKO MODE', 312, 2,
 'https://exemplo.com/sickomode.mp3', 'https://exemplo.com/astroworld.jpg'),

(5, 7, 1, 'BUTTERFLY EFFECT', 190, 3,
 'https://exemplo.com/butterflyeffect.mp3', 'https://exemplo.com/astroworld.jpg'),

-- MAQUINA DO TEMPO
(4, 7, 2, '777-666', 180, 1,
 'https://exemplo.com/777666.mp3', 'https://exemplo.com/maquinadotempo.jpg'),

(4, 7, 2, '� SAL', 180, 2,
 'https://exemplo.com/esal.mp3', 'https://exemplo.com/maquinadotempo.jpg'),

(4, 7, 2, 'ANTES', 180, 3,
 'https://exemplo.com/antes.mp3', 'https://exemplo.com/maquinadotempo.jpg'),

-- GRADUATION
(3, 3, 3, 'Stronger', 312, 1,
 'https://exemplo.com/stronger.mp3', 'https://exemplo.com/graduation.jpg'),

(3, 3, 3, 'Good Life', 207, 2,
 'https://exemplo.com/goodlife.mp3', 'https://exemplo.com/graduation.jpg'),

(3, 3, 3, 'Flashing Lights', 237, 3,
 'https://exemplo.com/flashinglights.mp3', 'https://exemplo.com/graduation.jpg');

-- =============================================
-- 12) INSERT - Playlist
-- =============================================
INSERT INTO Playlist
(IdUsuario, Nome, Descricao, CapaUrl, Publica)
VALUES
(1, 'Minhas Favoritas', 'Minhas m�sicas favoritas',
 'https://exemplo.com/favoritas.jpg', 1),

(6, 'Sertanejo', 'Minhas m�sicas sertanejas',
 'https://exemplo.com/sertanejo.jpg', 0),

(7, 'Treino', 'M�sicas para treinar',
 'https://exemplo.com/treino.jpg', 1);

 -- =============================================
-- 12) INSERT - PlaylistMusica
-- =============================================

INSERT INTO PlaylistMusica
    (IdPlaylist, IdMusica, Ordem)
VALUES
    (1, 4, 1),
    (1, 5, 2),
    (1, 6, 3),
    (2, 1, 1),
    (2, 2, 2),
    (3, 4, 1),
    (3, 7, 2),
    (3, 10, 3);
    GO;


-- =============================================
-- 13) TRIGGER - SOMENTE ARTISTAS E ADMINS PUBLICAM
-- =============================================

CREATE TRIGGER TR_Musica_SomenteArtistaOuAdmin
ON Musica
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted I
        INNER JOIN Usuario U
            ON I.IdUsuario = U.IdUsuario
        WHERE U.NivelAcesso NOT IN (1, 2)
    )
    BEGIN
        ROLLBACK TRANSACTION;

        THROW 50001,
        'Somente artistas e administradores podem publicar musicas.',
        1;
    END
END;
GO

-- TRIGGER DO ALBUM

CREATE TRIGGER TR_Album_SomenteArtistaOuAdmin
ON Album
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted I
        INNER JOIN Usuario U
            ON I.IdUsuario = U.IdUsuario
        WHERE U.NivelAcesso NOT IN (1, 2)
    )
    BEGIN
        ROLLBACK TRANSACTION;

        THROW 50001,
        'Somente artistas e administradores podem publicar �lbuns.',
        1;
    END
END;
GO

-- =============================================
-- 12) CONSULTAS DE TESTE
-- =============================================

-- Visualizar todos os usuarios
SELECT * FROM Usuario;

-- Visualizar todos os planos
SELECT * FROM Plano;

-- Visualizar todos os generos
SELECT * FROM Genero;

-- Visualizar todas as playlists
SELECT * FROM Playlist;

-- Visualizar todos os albuns
SELECT * FROM Album;

-- Visualizar musicas
SELECT * FROM Musica

--Visualizar musicas na playlist
SELECT * FROM PlaylistMusica

-- Visualizar usuarios com o nome do plano
SELECT
    U.IdUsuario,
    U.Nome,
    U.Email,
    U.DataNascimento,
    U.NivelAcesso,
    U.IdPlano,
    P.Nome AS NomePlano,
    U.Ativo,
    U.DataCadastro
FROM Usuario U
INNER JOIN Plano P
    ON U.IdPlano = P.IdPlano;

-- Visualizar musicas e seus artistas
SELECT
    M.IdMusica,
    M.Titulo,
    U.Nome AS Artista,
    G.Nome AS Genero,
    M.DuracaoSegundos,
    M.DataPublicacao
FROM Musica M
INNER JOIN Usuario U
    ON M.IdUsuario = U.IdUsuario
INNER JOIN Genero G
    ON M.IdGenero = G.IdGenero;

-- Visualizar playlists e seus proprietarios
SELECT
    P.IdPlaylist,
    P.Nome AS Playlist,
    U.Nome AS Proprietario,
    P.DataCriacao,
    P.Publica
FROM Playlist P
INNER JOIN Usuario U
    ON P.IdUsuario = U.IdUsuario;

-- Visualizar albuns e seus artistas
SELECT
    A.IdAlbum,
    A.Nome AS Album,
    U.Nome AS Artista,
    A.DataLancamento
FROM Album A
INNER JOIN Usuario U
    ON A.IdUsuario = U.IdUsuario;

-- CONSULTAR ALBUNS E ARTISTAS(sem data lan�amento)
SELECT
    A.IdAlbum,
    A.Nome AS Album,
    U.Nome AS Artista
FROM Album A
INNER JOIN Usuario U
    ON A.IdUsuario = U.IdUsuario;

GO

-- Consultar Musicas de cada playlist e sua ordem 
SELECT
    P.IdPlaylist,
    P.Nome AS Playlist,
    M.IdMusica,
    M.Titulo AS Musica,
    PM.Ordem,
    PM.DataAdicao
FROM Playlist P
INNER JOIN PlaylistMusica PM
    ON P.IdPlaylist = PM.IdPlaylist
INNER JOIN Musica M
    ON PM.IdMusica = M.IdMusica
ORDER BY
    P.IdPlaylist,
    PM.Ordem;


-- Consulta ordenando quantidade de musica em cada playlist
SELECT
    P.IdPlaylist,
    P.Nome AS Playlist,
    COUNT(PM.IdMusica) AS QuantidadeMusicas
FROM Playlist P
LEFT JOIN PlaylistMusica PM
    ON P.IdPlaylist = PM.IdPlaylist
GROUP BY
    P.IdPlaylist,
    P.Nome; 