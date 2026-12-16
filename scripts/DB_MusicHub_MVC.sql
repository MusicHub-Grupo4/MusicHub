-- =============================================
-- BANCO DE DADOS COMPLETO - MUSICHUB_2DT
-- =============================================
CREATE DATABASE MusicHub_2DT;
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
GO

INSERT INTO Plano (IdPlano, Nome)
VALUES
(0, 'Free'),
(1, 'Premium');
GO

-- =============================================
-- 2) TABELA USUARIO
-- =============================================
CREATE TABLE Usuario (
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(120) NOT NULL,
    Email VARCHAR(180) NOT NULL UNIQUE,
    Senha VARCHAR(255) NOT NULL,
    DataNascimento DATE NOT NULL,

    -- 0 = Usuario comum | 1 = Artista | 2 = Administrador
    NivelAcesso TINYINT NOT NULL DEFAULT 0,

    -- 0 = Free | 1 = Premium
    IdPlano INT NOT NULL DEFAULT 0,

    Biografia VARCHAR(1000) NULL,
    FotoUrl VARCHAR(500) NULL,
    Ativo BIT NOT NULL DEFAULT 1,
    DataCadastro DATETIME2 NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT CK_Usuario_NivelAcesso CHECK (NivelAcesso IN (0, 1, 2)),
    CONSTRAINT FK_Usuario_Plano FOREIGN KEY (IdPlano) REFERENCES Plano(IdPlano)
);
GO

-- =============================================
-- 3) TABELA GENERO
-- =============================================
CREATE TABLE Genero (
    IdGenero INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(80) NOT NULL UNIQUE
);
GO

-- =============================================
-- 4) TABELA ALBUM
-- =============================================
CREATE TABLE Album (
    IdAlbum INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario INT NOT NULL,
    Nome VARCHAR(150) NOT NULL,
    Descricao VARCHAR(500) NULL,
    CapaUrl VARCHAR(500) NULL,
    DataLancamento DATE NULL,

    CONSTRAINT FK_Album_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario),
    CONSTRAINT UQ_Album_IdAlbum_IdUsuario UNIQUE (IdAlbum, IdUsuario)
);
GO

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

    CONSTRAINT CK_Musica_Duracao CHECK (DuracaoSegundos > 0),
    CONSTRAINT CK_Musica_NumeroFaixa CHECK (NumeroFaixa IS NULL OR NumeroFaixa > 0),
    CONSTRAINT FK_Musica_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario),
    CONSTRAINT FK_Musica_Genero FOREIGN KEY (IdGenero) REFERENCES Genero(IdGenero),
    CONSTRAINT FK_Musica_Album_Usuario FOREIGN KEY (IdAlbum, IdUsuario) REFERENCES Album(IdAlbum, IdUsuario)
);
GO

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

    CONSTRAINT FK_Playlist_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario)
);
GO

-- =============================================
-- 7) TABELA PLAYLISTMUSICA
-- =============================================
CREATE TABLE PlaylistMusica (
    IdPlaylistMusica INT IDENTITY(1,1) PRIMARY KEY,
    IdPlaylist INT NOT NULL,
    IdMusica INT NOT NULL,
    DataAdicao DATETIME2 NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Ordem INT NOT NULL,

    CONSTRAINT FK_PlaylistMusica_Playlist FOREIGN KEY (IdPlaylist) REFERENCES Playlist(IdPlaylist),
    CONSTRAINT FK_PlaylistMusica_Musica FOREIGN KEY (IdMusica) REFERENCES Musica(IdMusica),
    CONSTRAINT UQ_PlaylistMusica UNIQUE (IdPlaylist, IdMusica),
    CONSTRAINT UQ_PlaylistMusica_Ordem UNIQUE (IdPlaylist, Ordem),
    CONSTRAINT CK_PlaylistMusica_Ordem CHECK (Ordem > 0)
);
GO

-- =============================================
-- 8) TRIGGERS DE VALIDACAO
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
        INNER JOIN Usuario U ON I.IdUsuario = U.IdUsuario
        WHERE U.NivelAcesso NOT IN (1, 2)
    )
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50001, 'Somente artistas e administradores podem publicar musicas.', 1;
    END
END;
GO

CREATE TRIGGER TR_Album_SomenteArtistaOuAdmin
ON Album
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted I
        INNER JOIN Usuario U ON I.IdUsuario = U.IdUsuario
        WHERE U.NivelAcesso NOT IN (1, 2)
    )
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50001, 'Somente artistas e administradores podem publicar albuns.', 1;
    END
END;
GO

-- =============================================
-- 9) CARGA INICIAL - GENEROS
-- =============================================
INSERT INTO Genero (Nome)
VALUES
('Sertanejo'), -- 1
('Funk'),      -- 2
('Pop'),       -- 3
('Eletronica'),-- 4
('MPB'),       -- 5
('Forró'),     -- 6
('Trap'),      -- 7
('Rock'),      -- 8
('Hip-Hop');   -- 9
GO

-- =============================================
-- 10) CARGA INICIAL - USUARIOS E ARTISTAS
-- =============================================
INSERT INTO Usuario
(Nome, Email, Senha, DataNascimento, NivelAcesso, IdPlano, Biografia, FotoUrl, Ativo)
VALUES
-- IDs 1 a 10 (Base original atualizada)
('Davi Nogueira', 'davi@music.com', 'senha123', '2008-10-03', 2, 0, NULL, NULL, 1),
('Vinicius Atanasio', 'vinicius@music.com', 'senha123', '1990-08-23', 2, 0, NULL, NULL, 1),
(
    'Kanye West',
    'kanye@email.com',
    'senha123',
    '1977-06-08',
    1,
    1,
    'Kanye West is an American rapper, record producer, and fashion designer from Chicago who emerged in the early 2000s as one of the most influential figures in modern hip-hop. Starting as a producer for Roc-A-Fella Records, he broke out as a solo artist with his critically acclaimed 2004 debut album The College Dropout, followed by landmark releases such as Late Registration, Graduation, 808s & Heartbreak, and My Beautiful Dark Twisted Fantasy. Known for constantly reinventing his sound across soul, electronic, orchestral, and experimental styles, he has won 24 Grammy Awards and shaped contemporary music and pop culture worldwide.',
    '/imgs/foto-perfil-kanye.jpg',
    1
),
(
    'Matuê',
    'matue@email.com',
    'senha123',
    '1993-10-11',
    1,
    1,
    'Matuê é um rapper, cantor e compositor cearense considerado um dos principais nomes do trap brasileiro. Fundador do selo 30PRAUM, ganhou destaque nacional com sucessos como "Kenny G" e consolidou sua relevância com os álbuns Máquina do Tempo e 333, marcando a cena pela estética visual inovadora e sonoridade melódica.',
    '/imgs/foto-perfil-matue.jpg',
    1
),
(
    'Travis Scott',
    'travis@email.com',
    'senha123',
    '1991-04-30',
    1,
    1,
    'Travis Scott is an American rapper, singer, and producer from Houston, Texas, known for blending dark, atmospheric production with high-energy trap. Rising to prominence with Rodeo and cementing his global status with Astroworld and Utopia, he has become one of modern hip-hop''s most influential creative forces, famed for his psychedelic soundscapes and immersive live shows.',
    '/imgs/foto-perfil-travis.jpg',
    1
),
('Ana', 'ana@email.com', 'senha123', '2002-06-25', 0, 0, NULL, NULL, 1),
('Pedro', 'pedro@email.com', 'senha123', '2001-09-14', 0, 1, NULL, NULL, 1),
('Julia', 'julia@email.com', 'senha123', '2003-02-28', 0, 0, NULL, NULL, 1),
('Lucas', 'lucas@email.com', 'senha123', '2000-12-10', 0, 1, NULL, NULL, 1),
('Fernanda', 'fernanda@email.com', 'senha123', '2004-04-17', 0, 0, NULL, NULL, 1),

-- ID 11 (Evanescence - mantém ID 11 para rota /PerfilDoArtista/Index/11)
(
    'Evanescence',
    'evanescence@email.com',
    'senha123',
    '1995-01-01',
    1,
    1,
    'When Evanescence stormed onto the scene in the early 2000s, they introduced a sound that captured the world''s attention. Their debut album Fallen became one of the most critically and commercially successful releases of the 21st century, earning two Grammy Awards and achieving diamond certification in the United States. Hit singles "Bring Me to Life" and "My Immortal" propelled the band into the spotlight, while 2006''s follow-up, The Open Door, deepened an unwavering connection with fans.',
    '/imgs/foto-perfil-Evanescense.svg',
    1
),

-- IDs 12, 13, 14 (Novos artistas)
('Mac Miller', 'macmiller@musichub.com', 'senha123', '1992-01-19', 1, 0, 'Rapper, cantor e produtor musical norte-americano.', '/imgs/foto-artista-macmiller.svg', 1),
('The Weeknd', 'theweeknd@musichub.com', 'senha123', '1990-02-16', 1, 0, 'Cantor, compositor e produtor musical canadense.', '/imgs/foto-artista-theweeknd.svg', 1),
('Drake', 'drake@musichub.com', 'senha123', '1986-10-24', 1, 0, 'Rapper, cantor e compositor canadense.', '/imgs/foto-artista-drake.jpg', 1);
GO

-- =============================================
-- 11) CARGA DE ALBUNS
-- =============================================
DECLARE @IdTravis INT = (SELECT IdUsuario FROM Usuario WHERE Email = 'travis@email.com');
DECLARE @IdMatue INT = (SELECT IdUsuario FROM Usuario WHERE Email = 'matue@email.com');
DECLARE @IdKanye INT = (SELECT IdUsuario FROM Usuario WHERE Email = 'kanye@email.com');
DECLARE @IdEvanescence INT = (SELECT IdUsuario FROM Usuario WHERE Email = 'evanescence@email.com');

INSERT INTO Album (IdUsuario, Nome, Descricao, CapaUrl, DataLancamento)
VALUES
-- Álbuns iniciais (IDs 1, 2, 3)
(@IdTravis, 'Astroworld', NULL, NULL, NULL),
(@IdMatue, 'Máquina do Tempo', 'Álbum de estreia de Matuê lançado em 2020 pelo selo 30PRAUM.', '/imgs/foto-album-maquina.jpeg', '2020-09-10'),
(@IdKanye, 'Graduation', 'Terceiro álbum de estúdio lançado em 2007, marcado por sintetizadores eletrônicos e grandes sucessos.', '/imgs/capa-album-graduation.jpg', '2007-09-11'),

-- Demais álbuns Kanye West
(@IdKanye, 'The College Dropout', 'Álbum de estreia lançado em 2004, vencedor do Grammy de Melhor Álbum de Rap.', '/imgs/capa-album-college-dropout.jpg', '2004-02-10'),
(@IdKanye, 'Late Registration', 'Segundo álbum de estúdio lançado em 2005 com arranjos orquestrais de Jon Brion.', '/imgs/capa-album-late-registration.jpg', '2005-08-30'),
(@IdKanye, '808s & Heartbreak', 'Quarto álbum de estúdio lançado em 2008, marcado pelo uso melódico de Auto-Tune e Roland TR-808.', '/imgs/capa-album-808s.jpg', '2008-11-24'),
(@IdKanye, 'My Beautiful Dark Twisted Fantasy', 'Quinto álbum de estúdio lançado em 2010, amplamente aclamado pela crítica.', '/imgs/capa-album-mbdtf.jpg', '2010-11-22'),
(@IdKanye, 'Yeezus', 'Sexto álbum de estúdio lançado em 2013, marcado por sonoridade industrial e experimental.', '/imgs/capa-album-yeezus.jpg', '2013-06-18'),
(@IdKanye, 'The Life of Pablo', 'Sétimo álbum de estúdio lançado em 2016, combinando elementos de gospel, trap e soul.', '/imgs/capa-album-tlop.jpg', '2016-02-14'),

-- 7 Álbuns Evanescence
(@IdEvanescence, 'Fallen', 'Álbum de estreia lançado em 2003 com os sucessos Bring Me to Life e My Immortal.', '/imgs/capa-album-fallen.svg', '2003-03-04'),
(@IdEvanescence, 'Anywhere But Home', 'Álbum ao vivo e DVD gravado em Paris, lançado em 2004.', '/imgs/discografia-anywhereButHome.svg', '2004-11-23'),
(@IdEvanescence, 'The Open Door', 'Segundo álbum de estúdio da banda, lançado em 2006.', '/imgs/discografia-theOpenDoor.svg', '2006-09-25'),
(@IdEvanescence, 'Evanescence', 'Terceiro álbum de estúdio autointitulado, lançado em 2011.', '/imgs/discografia-evansecense.svg', '2011-10-07'),
(@IdEvanescence, 'Synthesis', 'Quarto álbum de estúdio com arranjos orquestrais e eletrônicos, lançado em 2017.', '/imgs/discografia-Security.svg', '2017-11-10'),
(@IdEvanescence, 'The Bitter Truth', 'Quinto álbum de estúdio da banda, lançado em 2021.', '/imgs/discografia-theBitterTruth.svg', '2021-03-26'),
(@IdEvanescence, 'Afterlife', 'Single e lançamento especial da banda.', '/imgs/discografia-AfterLife.svg', '2025-03-28');
GO

-- =============================================
-- 12) CARGA DE MUSICAS
-- =============================================
DECLARE @IdTravis INT = (SELECT IdUsuario FROM Usuario WHERE Email = 'travis@email.com');
DECLARE @IdMatue INT = (SELECT IdUsuario FROM Usuario WHERE Email = 'matue@email.com');
DECLARE @IdKanye INT = (SELECT IdUsuario FROM Usuario WHERE Email = 'kanye@email.com');
DECLARE @IdEvanescence INT = (SELECT IdUsuario FROM Usuario WHERE Email = 'evanescence@email.com');

DECLARE @IdPop INT = (SELECT IdGenero FROM Genero WHERE Nome = 'Pop');
DECLARE @IdTrap INT = (SELECT IdGenero FROM Genero WHERE Nome = 'Trap');
DECLARE @IdRock INT = (SELECT IdGenero FROM Genero WHERE Nome = 'Rock');
DECLARE @IdHipHop INT = (SELECT IdGenero FROM Genero WHERE Nome = 'Hip-Hop');

DECLARE @IdAstroworld INT = (SELECT IdAlbum FROM Album WHERE IdUsuario = @IdTravis AND Nome = 'Astroworld');
DECLARE @IdMaquina INT = (SELECT IdAlbum FROM Album WHERE IdUsuario = @IdMatue AND Nome = 'Máquina do Tempo');

DECLARE @IdGraduation INT = (SELECT IdAlbum FROM Album WHERE IdUsuario = @IdKanye AND Nome = 'Graduation');
DECLARE @IdDropout INT = (SELECT IdAlbum FROM Album WHERE IdUsuario = @IdKanye AND Nome = 'The College Dropout');
DECLARE @IdLateReg INT = (SELECT IdAlbum FROM Album WHERE IdUsuario = @IdKanye AND Nome = 'Late Registration');
DECLARE @Id808s INT = (SELECT IdAlbum FROM Album WHERE IdUsuario = @IdKanye AND Nome = '808s & Heartbreak');
DECLARE @IdMBDTF INT = (SELECT IdAlbum FROM Album WHERE IdUsuario = @IdKanye AND Nome = 'My Beautiful Dark Twisted Fantasy');
DECLARE @IdYeezus INT = (SELECT IdAlbum FROM Album WHERE IdUsuario = @IdKanye AND Nome = 'Yeezus');
DECLARE @IdTLOP INT = (SELECT IdAlbum FROM Album WHERE IdUsuario = @IdKanye AND Nome = 'The Life of Pablo');

DECLARE @IdFallen INT = (SELECT IdAlbum FROM Album WHERE IdUsuario = @IdEvanescence AND Nome = 'Fallen');
DECLARE @IdOpenDoor INT = (SELECT IdAlbum FROM Album WHERE IdUsuario = @IdEvanescence AND Nome = 'The Open Door');
DECLARE @IdEvanAlbum INT = (SELECT IdAlbum FROM Album WHERE IdUsuario = @IdEvanescence AND Nome = 'Evanescence');
DECLARE @IdBitterTruth INT = (SELECT IdAlbum FROM Album WHERE IdUsuario = @IdEvanescence AND Nome = 'The Bitter Truth');

INSERT INTO Musica (IdUsuario, IdGenero, IdAlbum, Titulo, DuracaoSegundos, NumeroFaixa, ArquivoAudioUrl, CapaUrl)
VALUES
-- Travis Scott (Astroworld)
(@IdTravis, @IdTrap, @IdAstroworld, 'STARGAZING', 270, 1, 'https://exemplo.com/stargazing.mp3', 'https://exemplo.com/astroworld.jpg'),
(@IdTravis, @IdTrap, @IdAstroworld, 'SICKO MODE', 312, 2, 'https://exemplo.com/sickomode.mp3', 'https://exemplo.com/astroworld.jpg'),
(@IdTravis, @IdTrap, @IdAstroworld, 'BUTTERFLY EFFECT', 190, 3, 'https://exemplo.com/butterflyeffect.mp3', 'https://exemplo.com/astroworld.jpg'),

-- Matuê (Máquina do Tempo)
(@IdMatue, @IdTrap, @IdMaquina, '777-666', 180, 1, 'https://exemplo.com/777666.mp3', 'https://exemplo.com/maquinadotempo.jpg'),
(@IdMatue, @IdTrap, @IdMaquina, 'É SAL', 180, 2, 'https://exemplo.com/esal.mp3', 'https://exemplo.com/maquinadotempo.jpg'),
(@IdMatue, @IdTrap, @IdMaquina, 'ANTES', 180, 3, 'https://exemplo.com/antes.mp3', 'https://exemplo.com/maquinadotempo.jpg'),
(@IdMatue, @IdTrap, @IdMaquina, 'Máquina do Tempo', 196, 4, '/audio/matue-mdt.mp3', '/imgs/foto-album-maquina.jpeg'),

-- Kanye West (Graduation + 10 músicas de discografia; músicas de teste removidas)
(@IdKanye, @IdPop, @IdGraduation, 'Stronger', 312, 1, 'https://exemplo.com/stronger.mp3', '/imgs/capa-album-graduation.jpg'),
(@IdKanye, @IdPop, @IdGraduation, 'Good Life', 207, 2, 'https://exemplo.com/goodlife.mp3', '/imgs/capa-album-graduation.jpg'),
(@IdKanye, @IdPop, @IdGraduation, 'Flashing Lights', 237, 3, 'https://exemplo.com/flashinglights.mp3', '/imgs/capa-album-graduation.jpg'),
(@IdKanye, @IdHipHop, @IdGraduation, 'Homecoming', 203, 4, '/audios/homecoming.mp3', '/imgs/capa-album-graduation.jpg'),
(@IdKanye, @IdHipHop, @IdDropout, 'Through the Wire', 221, 19, '/audios/through-the-wire.mp3', '/imgs/capa-album-college-dropout.jpg'),
(@IdKanye, @IdHipHop, @IdDropout, 'Jesus Walks', 193, 7, '/audios/jesus-walks.mp3', '/imgs/capa-album-college-dropout.jpg'),
(@IdKanye, @IdHipHop, @IdLateReg, 'Gold Digger', 207, 4, '/audios/gold-digger.mp3', '/imgs/capa-album-late-registration.jpg'),
(@IdKanye, @IdHipHop, @Id808s, 'Heartless', 211, 3, '/audios/heartless.mp3', '/imgs/capa-album-808s.jpg'),
(@IdKanye, @IdHipHop, @IdMBDTF, 'POWER', 292, 3, '/audios/power.mp3', '/imgs/capa-album-mbdtf.jpg'),
(@IdKanye, @IdHipHop, @IdMBDTF, 'Runaway', 547, 9, '/audios/runaway.mp3', '/imgs/capa-album-mbdtf.jpg'),
(@IdKanye, @IdHipHop, @IdYeezus, 'Black Skinhead', 188, 2, '/audios/black-skinhead.mp3', '/imgs/capa-album-yeezus.jpg'),
(@IdKanye, @IdHipHop, @IdYeezus, 'Bound 2', 229, 10, '/audios/bound-2.mp3', '/imgs/capa-album-yeezus.jpg'),
(@IdKanye, @IdHipHop, @IdTLOP, 'Father Stretch My Hands Pt. 1', 135, 2, '/audios/father-stretch-my-hands.mp3', '/imgs/capa-album-tlop.jpg'),

-- Evanescence (10 músicas)
(@IdEvanescence, @IdRock, @IdFallen, 'Going Under', 214, 1, '/audios/going-under.mp3', '/imgs/capa-album-fallen.svg'),
(@IdEvanescence, @IdRock, @IdFallen, 'Bring Me To Life', 235, 2, '/audios/bring-me-to-life.mp3', '/imgs/capa-album-fallen.svg'),
(@IdEvanescence, @IdRock, @IdFallen, 'Everybody''s Fool', 195, 3, '/audios/everybodys-fool.mp3', '/imgs/capa-album-fallen.svg'),
(@IdEvanescence, @IdRock, @IdFallen, 'My Immortal', 262, 4, '/audios/my-immortal.mp3', '/imgs/capa-album-fallen.svg'),
(@IdEvanescence, @IdRock, @IdFallen, 'Tourniquet', 278, 6, '/audios/tourniquet.mp3', '/imgs/capa-album-fallen.svg'),
(@IdEvanescence, @IdRock, @IdOpenDoor, 'Sweet Sacrifice', 185, 1, '/audios/sweet-sacrifice.mp3', '/imgs/discografia-theOpenDoor.svg'),
(@IdEvanescence, @IdRock, @IdOpenDoor, 'Call Me When You''re Sober', 214, 2, '/audios/call-me-when-youre-sober.mp3', '/imgs/discografia-theOpenDoor.svg'),
(@IdEvanescence, @IdRock, @IdOpenDoor, 'Lithium', 224, 4, '/audios/lithium.mp3', '/imgs/discografia-theOpenDoor.svg'),
(@IdEvanescence, @IdRock, @IdEvanAlbum, 'What You Want', 221, 1, '/audios/what-you-want.mp3', '/imgs/discografia-evansecense.svg'),
(@IdEvanescence, @IdRock, @IdBitterTruth, 'Wasted on You', 264, 3, '/audios/wasted-on-you.mp3', '/imgs/discografia-theBitterTruth.svg');
GO

-- =============================================
-- 13) CARGA DE PLAYLISTS E PLAYLISTMUSICA
-- =============================================
-- Mantém a mesma sequência de IDs (Playlist 1 removida depois, 2 e 3 atualizadas, novas inseridas)
INSERT INTO Playlist (IdUsuario, Nome, Descricao, CapaUrl, Publica)
VALUES
(1, 'Minhas Favoritas', 'Minhas músicas favoritas', 'https://exemplo.com/favoritas.jpg', 1),
(6, 'Sertanejo', 'Minhas músicas sertanejas', '/imgs/foto-playlist-sertanejo.jpeg', 1),
(7, 'Treino', 'Músicas para treinar', '/imgs/foto-playlist-treino.jpeg', 1),
(2, 'Seleção diária', NULL, '/imgs/foto-playlist-diaria.png', 0),
(7, 'Trap, hip-hop e batidas pesadas', NULL, '/imgs/foto-playlist-trap.png', 1),
(10, 'EletroTechno', NULL, '/imgs/foto-playlist-eletro.png', 1);
GO

-- Vincula músicas existentes nas playlists 2 e 3
DECLARE @IdStargazing INT = (SELECT TOP 1 IdMusica FROM Musica WHERE Titulo = 'STARGAZING');
DECLARE @Id777 INT = (SELECT TOP 1 IdMusica FROM Musica WHERE Titulo = '777-666');
DECLARE @IdStronger INT = (SELECT TOP 1 IdMusica FROM Musica WHERE Titulo = 'Stronger');

INSERT INTO PlaylistMusica (IdPlaylist, IdMusica, Ordem)
VALUES
(3, @IdStargazing, 1),
(3, @Id777, 2),
(3, @IdStronger, 3);
GO

-- Remove a Playlist 1 conforme script de atualização
DELETE FROM PlaylistMusica WHERE IdPlaylist = 1;
DELETE FROM Playlist WHERE IdPlaylist = 1;
GO

-- =============================================
-- 14) CONFERÊNCIA FINAL DO BANCO
-- =============================================
SELECT IdUsuario, Nome, Email, NivelAcesso, Ativo, FotoUrl
FROM Usuario
ORDER BY IdUsuario;
GO

SELECT u.IdUsuario, u.Nome AS Artista, COUNT(DISTINCT a.IdAlbum) AS TotalAlbuns, COUNT(DISTINCT m.IdMusica) AS TotalMusicas
FROM Usuario u
LEFT JOIN Album a ON a.IdUsuario = u.IdUsuario
LEFT JOIN Musica m ON m.IdUsuario = u.IdUsuario
WHERE u.NivelAcesso = 1
GROUP BY u.IdUsuario, u.Nome
ORDER BY u.IdUsuario;
GO

SELECT IdPlaylist, IdUsuario, Nome, CapaUrl, Publica
FROM Playlist
ORDER BY IdPlaylist;
GO