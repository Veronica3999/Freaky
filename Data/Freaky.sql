CREATE TABLE Products(
id INT IDENTITY(1,1) PRIMARY KEY,
name NVARCHAR(100),
description NVARCHAR(200),
image NVARCHAR(200),
brand NVARCHAR(50),
sku NVARCHAR(6),
price INT NOT NULL,
categoryId INT NOT NULL,
publishDate DATETIME2 NOT NULL,
created_at DATETIME2 NOT NULL,
slug NVARCHAR(50)
);
INSERT INTO Products(name,description,image,brand,sku,price,categoryId,publishDate,created_at,slug)
VALUES
('byxor','Lorem ipsum dolor sni to so lob','http://placehold.co/600x500','levis','AAA111',199,1,'2025-01-02','2025-01-01','svarta-byxor');

CREATE TABLE Categories(
id INT IDENTITY(1,1) PRIMARY KEY,
name NVARCHAR(100),
image NVARCHAR(250)
);
INSERT INTO Categories(name,image)
VALUES
('Nyhet','http://placehold.co/600x500'),
('Byxor','http://placehold.co/600x500'),
('Skor','http://placehold.co/600x500');