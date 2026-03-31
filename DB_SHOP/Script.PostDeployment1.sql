/*
Post-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be appended to the build script.		
 Use SQLCMD syntax to include a file in the post-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the post-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/

--INSERT INTO [dbo].[Shop] ([Name], [Description], [Price], [CreatedDate]) VALUES
--('Laptop', 'A high-performance laptop suitable for gaming and work.', 999.99, GETDATE()),
--('Smartphone', 'A latest model smartphone with advanced features.', 699.99, GETDATE()),
--('Headphones', 'Noise-cancelling over-ear headphones.', 199.99, GETDATE()),
--('Smartwatch', 'A smartwatch with fitness tracking capabilities.', 299.99, GETDATE()),
--('Tablet', 'A lightweight tablet perfect for media consumption.', 399.99, GETDATE()),
--('Camera', 'A digital camera with high resolution and optical zoom.', 499.99, GETDATE()),
--('Printer', 'A wireless printer suitable for home and office use.', 149.99, GETDATE()),
--('Monitor', 'A 27-inch 4K UHD monitor for stunning visuals.', 349.99, GETDATE()),
--('Keyboard', 'A mechanical keyboard with customizable RGB lighting.', 89.99, GETDATE()),
--('Mouse', 'An ergonomic wireless mouse with adjustable DPI.', 49.99, GETDATE());

--INSERT INTO [dbo].[Brand] ([Id], [Name]) VALUES
--(1, 'TechBrand'),
--(2, 'GadgetCo'),
--(3, 'ElectroWorld'),
--(4, 'DeviceMasters'),
--(5, 'Innovatech'),
--(6, 'FutureTech'),
--(7, 'SmartGizmo'),
--(8, 'NextGen Electronics'),
--(9, 'DigitalHub'),
--(10, 'TechSolutions');
