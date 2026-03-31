CREATE TABLE [dbo].[Product]
(
	[Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Code] BIGINT UNIQUE NOT NULL,

	[BrandId] INT NOT NULL FOREIGN KEY REFERENCES [Brand](Id),

	[Name] NVARCHAR(255) NOT NULL,

	[PriceForSale] DECIMAL(18, 2) NOT NULL,
	[PriceDealer] DECIMAL(18, 2) NOT NULL,

	[Weight] DECIMAL(10,3) NOT NULL,
	[Depth] Decimal(10,2) NOT NULL,
	[Height] Decimal(10,2) NOT NULL,
	[Width] Decimal(10,2) NOT NULL,
	
	[Amount] INT NOT NULL
)
