-- ============================================
-- Sistema de Gestao Comunitaria
-- Script de criacao da base de dados MySQL
-- ============================================

CREATE DATABASE IF NOT EXISTS gestao_comunitaria
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE gestao_comunitaria;

CREATE TABLE IF NOT EXISTS membros (
    id               INT AUTO_INCREMENT PRIMARY KEY,
    nome             VARCHAR(150) NOT NULL,
    idade            INT          NOT NULL,
    genero           VARCHAR(20)  NOT NULL,
    escolaridade     VARCHAR(80)  NOT NULL,
    num_filhos       INT          NOT NULL DEFAULT 0,
    doenca_especial  VARCHAR(200) NOT NULL DEFAULT 'Nenhuma',
    residencia       VARCHAR(200) NOT NULL,
    telefone         VARCHAR(20),
    data_registo     DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Dados de exemplo
INSERT INTO membros (nome, idade, genero, escolaridade, num_filhos, doenca_especial, residencia, telefone) VALUES
('Ana Maria Cossa',    35, 'Feminino',  'Licenciatura',     3, 'Nenhuma',     'Matola, Bairro Acordos de Lusaka', '847000001'),
('Carlos Sitoe',       42, 'Masculino', 'Ensino Secundario', 2, 'Diabetes',   'Maputo, Bairro Central',           '847000002'),
('Fatima Machava',     28, 'Feminino',  'Ensino Primario',   1, 'Nenhuma',    'Matola, Bairro Infulene',          '847000003'),
('Joao Nhamposse',     67, 'Masculino', 'Sem Escolaridade',  5, 'Hipertensao','Maputo, Bairro Polana Canico',     '847000004'),
('Lidia Cuna',         10, 'Feminino',  'Ensino Primario',   0, 'Nenhuma',    'Matola, Bairro Machava',           '847000005'),
('Pedro Mahumane',     16, 'Masculino', 'Ensino Secundario', 0, 'Nenhuma',    'Maputo, Bairro Chamanculo',        '847000006'),
('Rosa Chichava',      55, 'Feminino',  'Licenciatura',      4, 'Nenhuma',    'Maputo, Bairro Sommerschield',     '847000007'),
('Manuel Muiambo',     72, 'Masculino', 'Ensino Primario',   6, 'Artrite',    'Matola, Bairro Khongolote',        '847000008'),
('Graca Tembe',         8, 'Feminino',  'Ensino Primario',   0, 'Asma',       'Maputo, Bairro Hulene',            '847000009'),
('Albino Banze',       30, 'Masculino', 'Mestrado',          2, 'Nenhuma',    'Maputo, Bairro Alto Mae',          '847000010');
