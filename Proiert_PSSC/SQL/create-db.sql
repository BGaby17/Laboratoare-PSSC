CREATE DATABASE MagazinPssc;
GO

USE MagazinPssc;
GO

CREATE TABLE [dbo].[Product](
    [ProductId] [int] IDENTITY(1,1) NOT NULL,
    [Code] [varchar](20) NOT NULL,       
    [Name] [varchar](100) NOT NULL,       
    [Price] [decimal](18, 2) NOT NULL,
    [Stock] [int] NOT NULL,
 CONSTRAINT [PK_Product] PRIMARY KEY CLUSTERED 
(
    [ProductId] ASC
)
) ON [PRIMARY]
GO

CREATE UNIQUE NONCLUSTERED INDEX [IX_Product_Code] ON [dbo].[Product]
(
    [Code] ASC
)
GO

CREATE TABLE [dbo].[OrderHeader](
    [OrderId] [int] IDENTITY(1,1) NOT NULL,
    [OrderCode] [varchar](50) NOT NULL,   
    [CustomerLastName] [varchar](100) NOT NULL,
    [CustomerFarstName] [varchar](100) NOT NULL,
    [CustomerAddress] [varchar](200) NOT NULL,
    [TotalPrice] [decimal](18, 2) NOT NULL,
    [PlacedDate] [datetime] NOT NULL,
 CONSTRAINT [PK_OrderHeader] PRIMARY KEY CLUSTERED 
(
    [OrderId] ASC
)
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[OrderLine](
    [LineId] [int] IDENTITY(1,1) NOT NULL,
    [OrderHeaderId] [int] NOT NULL,       
    [ProductId] [int] NOT NULL,           
    [Quantity] [int] NOT NULL,
    [PriceAtOrderTime] [decimal](18, 2) NOT NULL, 
 CONSTRAINT [PK_OrderLine] PRIMARY KEY CLUSTERED 
(
    [LineId] ASC
)
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[OrderLine]  WITH CHECK ADD  CONSTRAINT [FK_OrderLine_OrderHeader] FOREIGN KEY([OrderHeaderId])
REFERENCES [dbo].[OrderHeader] ([OrderId])
ON DELETE CASCADE 
GO

ALTER TABLE [dbo].[OrderLine] CHECK CONSTRAINT [FK_OrderLine_OrderHeader]
GO

ALTER TABLE [dbo].[OrderLine]  WITH CHECK ADD  CONSTRAINT [FK_OrderLine_Product] FOREIGN KEY([ProductId])
REFERENCES [dbo].[Product] ([ProductId])
GO

ALTER TABLE [dbo].[OrderLine] CHECK CONSTRAINT [FK_OrderLine_Product]
GO