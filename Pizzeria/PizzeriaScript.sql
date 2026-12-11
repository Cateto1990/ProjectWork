

-- 1. Tavoli
CREATE TABLE Tavolo (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Numero INT NOT NULL UNIQUE,
    Posti INT NOT NULL CHECK (Posti > 0)
);

-- 2. Listino prezzi
CREATE TABLE Prodotto (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(100) NOT NULL UNIQUE,
    Descrizione VARCHAR(255) NULL, -- es. "Pomodoro, mozzarella, basilico"
    Prezzo DECIMAL(10, 2) NOT NULL CHECK (Prezzo >= 0),
    Tipo VARCHAR(20) NOT NULL, -- 'Pizza', 'Bibita', 'Dolce'
    Attivo BIT NOT NULL DEFAULT 1, -- 0 = nascosto dal listino, storico conservato
    CONSTRAINT CK_Prodotto_Tipo CHECK (Tipo IN ('Pizza', 'Bibita', 'Dolce'))
);

-- 3. Ingredienti extra 
CREATE TABLE Ingrediente (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(100) NOT NULL UNIQUE,
    CostoAggiunta DECIMAL(10, 2) NOT NULL CHECK (CostoAggiunta >= 0),
    Attivo BIT NOT NULL DEFAULT 1
);

-- 4. Ordine associato a un tavolo
CREATE TABLE Ordine (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TavoloId INT NOT NULL,
    DataOra DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    Stato VARCHAR(20) NOT NULL DEFAULT 'Aperto', -- 'Aperto', 'Pagato'
    Totale DECIMAL(10, 2) NOT NULL DEFAULT 0 CHECK (Totale >= 0),
    MetodoPagamento VARCHAR(20) NULL, -- 'Contanti', 'Carta'
    DataPagamento DATETIME2 NULL,
    CONSTRAINT CK_Ordine_Stato CHECK (Stato IN ('Aperto', 'Pagato')),
    CONSTRAINT CK_Ordine_Metodo CHECK (MetodoPagamento IN ('Contanti', 'Carta')),
    CONSTRAINT CK_Ordine_Pagato CHECK (
        Stato = 'Aperto'
        OR (MetodoPagamento IS NOT NULL AND DataPagamento IS NOT NULL)
    ),
    CONSTRAINT FK_Ordine_Tavolo FOREIGN KEY (TavoloId) REFERENCES Tavolo(Id)
);

-- Un solo ordine aperto per tavolo
CREATE UNIQUE INDEX UX_Ordine_TavoloAperto ON Ordine(TavoloId) WHERE Stato = 'Aperto';

-- 5. Righe dell'ordine, con lo stato per la cucina
CREATE TABLE RigaOrdine (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OrdineId INT NOT NULL,
    ProdottoId INT NOT NULL,
    Quantita INT NOT NULL DEFAULT 1 CHECK (Quantita > 0),
    PrezzoUnitario DECIMAL(10, 2) NOT NULL CHECK (PrezzoUnitario >= 0), -- prezzo al momento dell'ordine
    StatoPreparazione VARCHAR(20) NOT NULL DEFAULT 'InAttesa', -- 'InAttesa', 'InPreparazione', 'Pronto'
    Note VARCHAR(255) NULL, -- note per la cucina e ingredienti tolti
    CONSTRAINT CK_RigaOrdine_Stato CHECK (StatoPreparazione IN ('InAttesa', 'InPreparazione', 'Pronto')),
    CONSTRAINT FK_RigaOrdine_Ordine FOREIGN KEY (OrdineId) REFERENCES Ordine(Id),
    CONSTRAINT FK_RigaOrdine_Prodotto FOREIGN KEY (ProdottoId) REFERENCES Prodotto(Id)
);

-- 6. Extra applicati a una riga dell'ordine
CREATE TABLE RigaOrdineIngrediente (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RigaOrdineId INT NOT NULL,
    IngredienteId INT NOT NULL,
    PrezzoApplicato DECIMAL(10, 2) NOT NULL CHECK (PrezzoApplicato >= 0), -- prezzo dell'extra al momento dell'ordine
    CONSTRAINT FK_RigaOrdineIngrediente_Riga FOREIGN KEY (RigaOrdineId) REFERENCES RigaOrdine(Id),
    CONSTRAINT FK_RigaOrdineIngrediente_Ingrediente FOREIGN KEY (IngredienteId) REFERENCES Ingrediente(Id)
);

SELECT * FROM RigaOrdineIngrediente


ALTER TABLE Tavolo ADD Occupato BIT NOT NULL DEFAULT 0;

INSERT INTO Tavolo (Numero, Posti) VALUES
(1, 4), (2, 4), (3, 8), (4, 6), (5, 4),
(6, 4), (7, 12), (8, 14), (9, 4);

UPDATE Tavolo SET Occupato = 1 WHERE Numero IN (3, 7);

SELECT * FROM Tavolo;


INSERT INTO Prodotto (Nome, Tipo, Prezzo, Attivo) VALUES
('Margherita', 'Pizza', 7.00, 1),
('Diavola', 'Pizza', 8.50, 1),
('Capricciosa', 'Pizza', 9.50, 1),
('Acqua Naturale', 'Bibita', 2.00, 1),
('Coca Cola', 'Bibita', 3.00, 1),
('Tiramisu', 'Dolce', 5.00, 1);


INSERT INTO Ingrediente (Nome, CostoAggiunta, Attivo) VALUES
('Bufala', 2.00, 1),
('Salame Piccante', 1.50, 1),
('Funghi', 1.00, 1),
('Prosciutto Cotto', 1.50, 1);


SELECT * FROM Tavolo;

SELECT * FROM Ordine;

ALTER TABLE Tavolo DROP COLUMN Occupato;

ALTER TABLE Tavolo
DROP CONSTRAINT DF__Tavolo__Occupato__5EBF139D;

ALTER TABLE Tavolo
DROP COLUMN Occupato;
