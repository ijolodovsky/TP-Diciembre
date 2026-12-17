-- Cambios sobre tu base TpDiciembreprog (correr DESPUES de tu script)
USE TpDiciembreprog
GO

-- 1. Disponible era varchar(50): lo pasamos a BIT para que C# lo lea como bool
ALTER TABLE Bicicleta ALTER COLUMN Disponible BIT NULL
GO

-- 2. Faltaban las bicicletas de ejemplo (punto 2.c de la consigna)
INSERT INTO Bicicleta (Marca, Modelo, Disponible) VALUES ('Venzo', 'Raptor', 1)
INSERT INTO Bicicleta (Marca, Modelo, Disponible) VALUES ('Trek', 'Marlin', 1)
INSERT INTO Bicicleta (Marca, Modelo, Disponible) VALUES ('Olmo', 'Flash', 1)
GO
