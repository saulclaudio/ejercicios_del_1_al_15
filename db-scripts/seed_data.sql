-- Script de datos dummy para FoodCampus
-- Base de Datos: SQL Server

-- Insertar Restaurantes (Máximo 15)
INSERT INTO Restaurante (Nombre, Especialidad, HorarioApertura, HorarioCierre) VALUES
('Comedor Central', 'Almuerzos Ejecutivos', '08:00:00', '16:00:00'),
('La Cafeta', 'Cafetería y Snacks', '07:00:00', '20:00:00'),
('Pizza Uni', 'Pizza y Pasta', '11:00:00', '21:00:00'),
('Burgers & Co', 'Hamburguesas', '12:00:00', '22:00:00'),
('Tacos del Campus', 'Comida Mexicana', '10:00:00', '18:00:00'),
('Sushi Roll', 'Comida Japonesa', '12:00:00', '20:00:00'),
('Ensaladas Fresh', 'Comida Saludable', '09:00:00', '17:00:00'),
('El Pollo Veloz', 'Pollo Frito', '11:30:00', '21:30:00'),
('Wok Station', 'Comida Asiática', '12:00:00', '20:30:00'),
('Sándwich Master', 'Sándwiches y Jugos', '07:30:00', '19:00:00'),
('Pastelería Dulce', 'Postres', '08:00:00', '18:00:00'),
('Kebab Real', 'Comida Árabe', '11:00:00', '21:00:00'),
('Parrilla Universitaria', 'Carnes a la Parrilla', '12:00:00', '16:00:00'),
('Veggie Life', 'Comida Vegana', '10:00:00', '19:00:00'),
('Batidos & Frutas', 'Bebidas Naturales', '08:00:00', '17:00:00');

-- Insertar Pedidos Históricos
-- IdUsuario se asume como IDs genéricos (1 al 5)
INSERT INTO Pedido (IdUsuario, FechaHora, CostoEnvio) VALUES
(1, '2024-03-01 12:30:00', 1.50),
(2, '2024-03-01 13:15:00', 0.00),
(3, '2024-03-02 08:45:00', 2.00),
(1, '2024-03-02 14:00:00', 1.00),
(4, '2024-03-03 19:20:00', 3.50),
(5, '2024-03-04 12:00:00', 1.50);

-- Insertar Detalle de Pedidos
-- IdPedido referencia a los IDs generados arriba (1 al 6)
-- IdPlatillo se asume como IDs genéricos (101, 102, etc.)
INSERT INTO DetallePedido (IdPedido, IdPlatillo, Cantidad, Subtotal) VALUES
(1, 101, 2, 12.00),
(1, 105, 1, 4.50),
(2, 201, 1, 8.00),
(3, 305, 3, 15.00),
(3, 310, 1, 3.50),
(4, 110, 2, 10.00),
(5, 405, 1, 15.50),
(5, 406, 2, 5.00),
(6, 501, 1, 7.50);
