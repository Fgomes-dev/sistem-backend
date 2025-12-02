-- criar bancos de dados
CREATE DATABASE programacao_do_zero;

USE programacao_do_zero;

--CRIAR TABALA USUÁRIO
CREATE TABLE usuario (
          id int NOT NULL AUTO_INCREMENT,
          nome VARCHAR (50) NOT NULL,
          sobrenome VARCHAR (150) NOT NULL,
          telefone VARCHAR (15) NOT NULL,
          email VARCHAR (50) NOT NULL,
          genero VARCHAR (20) NOT NULL,
          senha VARCHAR (30) NOT NULL,
          PRIMARY KEY (id)
);
--TABELA DE ENDEREÇO
CREATE TABLE endereco (
	id INT NOT NULL AUTO_INCREMENT,
    estado VARCHAR (2) NOT NULL,
    cidade VARCHAR (225) NOT NULL,
    bairro VARCHAR (150) NOT NULL,
    rua VARCHAR (150) NOT NULL,
    numero VARCHAR (30) NOT NULL,
    complemento VARCHAR (150) NOT NULL,
    cep VARCHAR (9) NOT NULL,
    PRIMARY KEY(id)
);
-- ALTERAR TABELA ENDEREÇO
ALTER TABLE endereco ADD usuario_id INT NOT NULL;

--ADICIONAR CHAVE ESTRANGEIRA
ALTER TABLE endereco ADD CONSTRAINT FK_usuario FOREIGN KEY (usuario_id) REFERENCES usuario(id);

-- INSERIR USUARIO
INSERT INTO usuario
(nome, sobrenome, telefone, email, genero, senha) 
VALUES 
('Felipe','Silva','(86)9 99999999' ,'felipe123@gmail.com' ,'Masculino' ,'amoMusica')

-- SELECIONA TODOS OS USUARIO
SELECT * FROM usuario;

--SELECIONAR UM USUÁRIO ESPECÍFICA
SELECT * FROM usuario WHERE email = 'rafayuri@gmail.com';

--ALTERAR USUARIO
SELECT * FROM usuario;

UPDATE usuario SET email = 'yuriBritoNeto@gmail.com' WHERE id = 2

--EXCLUIR USUARIO OU VÁRIOS
DELETE FROM usuario WHERE id = 2
--OU
DELETE FROM usuario WHERE id in(2,4,6,7)
--OU 
DELETE FROM usuario WHERE id > 2

-- EM ESPECIAL QUE APAGA TODOS OS DADOS E COMEÇA O CONTADOR DO ZERO
TRUNCATE TABLE usuario;

--CHAVE DE SEGURANÇA PARA O USUÁRIO.
ALTER TABLE usuario ADD usuarioGuid VARCHAR(36) NOT NULL;

-- APAGAR UMA COLUNA.
ALTER TABLE usuario DROP COLUMN x;

--MOSTRAR A DESCRIÇÃO DAS LISTA NA HORIZONTAL.
DESCRIBE usuario;



