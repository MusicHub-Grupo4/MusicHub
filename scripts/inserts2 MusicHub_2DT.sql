use MusicHub_2DT
select Nome from Usuario where IdUsuario = 4

update playlist set CapaUrl = '/imgs/foto-playlist-sertanejo.jpeg' where IdPlaylist = 2
update playlist set capaurl = '/imgs/foto-playlist-treino.jpeg' where IdPlaylist = 3

UPDATE Album
SET DataLancamento = '2020/09/10'
WHERE IdUsuario = 4

  SELECT
    Titulo,
    CapaUrl,
    ArquivoAudioUrl
FROM Musica
WHERE IdUsuario = 4;

 update usuario set FotoUrl = '/imgs/foto-perfil-kayne2.jpg' where IdUsuario = 3
 select * from Usuario
 SELECT * from Musica
 select * from Genero

INSERT into Usuario(Nome, Email, Senha, DataNascimento, NivelAcesso, IdPlano, Biografia, FotoUrl)
VALUES
    ('Vintage Culture', 'vintage@email.com', 'senha123', '1993-07-07', 1, 0,
     'Vintage is a Brazilian electronic music producer and DJ known for blending deep house, melodic rhythms, and immersive sounds. With a distinctive musical identity, he creates atmospheric experiences that connect people through music and bring energy to every dancefloor.', '/imgs/foto-perfil-vintage.jpg'),

    ('Black Coffee', 'blackcoffee@email.com', 'senha123', '1976-03-11', 1, 0,
     'Black Coffee is a globally acclaimed South African DJ and music producer, celebrated for his unique blend of Afro-house, deep house, and African rhythms. His signature sound combines soulful melodies and sophisticated electronic production, creating unforgettable musical journeys that transcend borders.', '/imgs/foto-perfil-black.jpg');


INSERT INTO Musica
    (Titulo, IdUsuario, ArquivoAudioUrl, IdGenero, CapaUrl, DataPublicacao, DuracaoSegundos)
VALUES
    ('Hotline Bling', 14, '/audio/Drake-HotlineBling.mp3', 3, '/imgs/foto-musica-hotline.jpg', '2020-09-10', 295),

    ('Programs', 12, '/audio/MacMiller-Programs.mp3', 3, '/imgs/foto-musica-programs.jpg', '2020-09-10', 190),

    ('Starboy', 13, '/audio/TheWeeknd-Starboy.mp3', 7, '/imgs/foto-musica-starboy.png', '2020-09-10', 273),

    ('Lost', 16, '/audio/Vintage-Lost.mp3', 4, '/imgs/foto-musica-lost.jpg', '2025-12-19', 217),

    ('Hasta Siempre X The Rapture III', 17, '/audio/HastaSiempre-BlackCoffee.mp3', 4, '/imgs/foto-musica-hasta.jpg', '2026-08-17', 112);


UPDATE Musica
SET ArquivoAudioUrl = '/audio/KanyeWest-Bound2.mp3'
WHERE Titulo = 'Bound 2';
   
    UPDATE Musica
SET CapaUrl = '/imgs/capa-album-yeezus.jpg'
WHERE Titulo = 'Bound 2';
