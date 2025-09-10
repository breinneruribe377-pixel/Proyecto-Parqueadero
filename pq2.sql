select * from Vehiculos
EXEC sp_rename 'Mantenimiento_Vehiculos', 'Mantenimiento_Vehiculo'
-- Cambiar todas las tarifas a 2000
UPDATE Tarifas SET CostoPorHora = 2000;
UPDATE Tarifas SET CostoPorHora = 2000 WHERE TipoVehiculo = 'Carro';
UPDATE Tarifas SET CostoPorHora = 2000 WHERE TipoVehiculo = 'Moto';
