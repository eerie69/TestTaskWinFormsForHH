-- Создаём БД
CREATE DATABASE HHWinFormsDB;
GO

USE HHWinFormsDB;
GO

-- Таблица статусов
CREATE TABLE dbo.[status] (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name VARCHAR(100) NOT NULL
);

-- Таблица должностей
CREATE TABLE dbo.[posts] (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name VARCHAR(100) NOT NULL
);

-- Таблица отделов
CREATE TABLE dbo.[deps] (
    id INT IDENTITY(1,1) PRIMARY KEY,
    name VARCHAR(100) NOT NULL
);

-- Таблица сотрудников
CREATE TABLE dbo.[persons] (
    id INT IDENTITY(1,1) PRIMARY KEY,
    first_name  VARCHAR(100) NOT NULL,
    second_name VARCHAR(100) NOT NULL,
    last_name   VARCHAR(100) NOT NULL,
    date_employ DATETIME NULL,
    date_uneploy DATETIME NULL,
    [status] INT NOT NULL,
    id_dep  INT NOT NULL,
    id_post INT NOT NULL,

    CONSTRAINT FK_persons_status FOREIGN KEY ([status]) REFERENCES dbo.[status](id),
    CONSTRAINT FK_persons_dep FOREIGN KEY (id_dep) REFERENCES dbo.[deps](id),
    CONSTRAINT FK_persons_post FOREIGN KEY (id_post) REFERENCES dbo.[posts](id)
);
GO



----------------------------------------------------------
------- Тестовые данные-------------
---------------------------------------------------------


USE HHWinFormsDB;
GO

-- Статусы
INSERT INTO dbo.[status] (name) VALUES
('Активный'),
('В отпуске'),
('Уволен');

-- Должности
INSERT INTO dbo.[posts] (name) VALUES
('Менеджер'),
('Разработчик'),
('Бухгалтер'),
('Дизайнер');

-- Отделы
INSERT INTO dbo.[deps] (name) VALUES
('IT'),
('Бухгалтерия'),
('Продажи'),
('HR');

-- Сотрудники
INSERT INTO dbo.[persons] 
(first_name, second_name, last_name, date_employ, date_uneploy, [status], id_dep, id_post)
VALUES
('Иван', 'Иванович', 'Петров', '20230115', NULL, 1, 1, 2),
('Анна', 'Сергеевна', 'Смирнова', '20220601', NULL, 1, 2, 1),
('Петр', 'Алексеевич', 'Иванов', '20210320', '20230710', 3, 3, 3),
('Мария', 'Николаевна', 'Кузнецова', '20201105', NULL, 2, 4, 4),
('Сергей', 'Викторович', 'Соколов', '20230210', NULL, 1, 1, 2),
('Екатерина', 'Павловна', 'Морозова', '20210917', '20230530', 3, 2, 1),
('Алексей', 'Дмитриевич', 'Новиков', '20221201', NULL, 1, 3, 2),
('Ольга', 'Игоревна', 'Федорова', '20230312', NULL, 1, 4, 4),
('Дмитрий', 'Андреевич', 'Семёнов', '20200825', '20221231', 3, 1, 2),
('Татьяна', 'Владимировна', 'Гусева', '20210514', NULL, 1, 2, 3);
GO