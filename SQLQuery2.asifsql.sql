CREATE TABLE BillItems
(
    BillItemId INT IDENTITY(1,1) PRIMARY KEY,
    BillId INT,
    ItemId INT,
    ItemName NVARCHAR(100),
    Manufacturer NVARCHAR(100),
    Price DECIMAL(10,2),
    Quantity INT,
    SubTotal DECIMAL(10,2)
);