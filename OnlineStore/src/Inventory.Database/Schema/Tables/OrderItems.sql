CREATE TABLE [dbo].[OrderItems] (
    [Id]        BIGINT IDENTITY (1, 1) NOT NULL,
    [OrderId]   BIGINT NOT NULL,
    [ProductId] BIGINT NOT NULL,
    [Quantity]  INT NOT NULL,
    [UnitPrice] DECIMAL (18, 2) NOT NULL,
    CONSTRAINT [PK_OrderItems] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_OrderItems_Orders] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Orders] ([Id]),
    CONSTRAINT [FK_OrderItems_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([Id])
);
