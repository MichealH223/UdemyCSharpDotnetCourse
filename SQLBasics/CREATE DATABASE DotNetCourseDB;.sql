CREATE DATABASE DotNetCourseDB;
GO 


USE DotNetCourseDB
GO

CREATE SCHEMA TutorialsAppScheema 
GO

CREATE TABLE TutorialsAppScheema.Computer
(
  computerId int IDENTITY (1,1) PRIMARY KEY,
  Motherboard nvarchar(255),
  CPUCores int,
  HasWifi bit,
  HasLTE decimal(18,4) ,
  ReleseDate datetime,
  Price decimal(18,4),
  VideoCard nvarchar(50),
)
GO 

SELECT [computerId],
       [Motherboard],
       [CPUCores],
       [HasWifi],
       [HasLTE],
       [ReleseDate],
       [Price],
       [VideoCard]
FROM TutorialsAppScheema.Computer

GO

-- SET IDENTITY_INSERT TutorialsAppScheema.Computer -- this allow you to insert a value into the identity column of a table.  remmember to turn it off after you are done inserting values into the identity column.


Insert INTO TutorialsAppScheema.Computer (Motherboard, CPUCores, HasWifi, HasLTE, ReleseDate, Price, VideoCard)
VALUES ('ASUS ROG STRIX B550-F', 8, 1, 0, '2021-03-15', 999.99, 'NVIDIA GeForce RTX 3070')

insert INTO TutorialsAppScheema.Computer (Motherboard, CPUCores, HasWifi, HasLTE, ReleseDate, Price, VideoCard)
VALUES ('MSI MPG Z490 GAMING EDGE WIFI', 10, 1, 0, '2020-05-20', 1199.99, 'NVIDIA GeForce RTX 3080')

UPDATE TutorialsAppScheema.Computer SET CPUCores = 12, Price = 1299.99 WHERE computerId = 2

