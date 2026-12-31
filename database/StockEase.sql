USE [master]
GO
/****** Object:  Database [StockEase_Part1]    Script Date: 22/05/2026 17:39:19 ******/
CREATE DATABASE [StockEase_Part1]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'StockEase_Part1', FILENAME = N'E:\SQL_SEE\MSSQL16.SQLEXPRESS\MSSQL\DATA\StockEase_Part1.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'StockEase_Part1_log', FILENAME = N'E:\SQL_SEE\MSSQL16.SQLEXPRESS\MSSQL\DATA\StockEase_Part1_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [StockEase_Part1].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [StockEase_Part1] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [StockEase_Part1] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [StockEase_Part1] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [StockEase_Part1] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [StockEase_Part1] SET ARITHABORT OFF 
GO
ALTER DATABASE [StockEase_Part1] SET AUTO_CLOSE ON 
GO
ALTER DATABASE [StockEase_Part1] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [StockEase_Part1] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [StockEase_Part1] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [StockEase_Part1] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [StockEase_Part1] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [StockEase_Part1] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [StockEase_Part1] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [StockEase_Part1] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [StockEase_Part1] SET  ENABLE_BROKER 
GO
ALTER DATABASE [StockEase_Part1] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [StockEase_Part1] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [StockEase_Part1] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [StockEase_Part1] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [StockEase_Part1] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [StockEase_Part1] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [StockEase_Part1] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [StockEase_Part1] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [StockEase_Part1] SET  MULTI_USER 
GO
ALTER DATABASE [StockEase_Part1] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [StockEase_Part1] SET DB_CHAINING OFF 
GO
ALTER DATABASE [StockEase_Part1] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [StockEase_Part1] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [StockEase_Part1] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [StockEase_Part1] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
ALTER DATABASE [StockEase_Part1] SET QUERY_STORE = ON
GO
ALTER DATABASE [StockEase_Part1] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [StockEase_Part1]
GO
/****** Object:  Table [dbo].[Products]    Script Date: 22/05/2026 17:39:20 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Products](
	[productId] [int] IDENTITY(1,1) NOT NULL,
	[productCode] [varchar](50) NOT NULL,
	[productName] [varchar](150) NOT NULL,
	[categoryId] [varchar](30) NOT NULL,
	[costPrice] [decimal](18, 2) NOT NULL,
	[sellingPrice] [decimal](18, 2) NOT NULL,
	[unit] [varchar](20) NOT NULL,
	[description] [varchar](100) NULL,
	[isActive] [bit] NOT NULL,
	[createdDate] [datetime] NOT NULL,
	[modifiedDate] [datetime] NULL,
	[Barcode] [varchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[productId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Roles]    Script Date: 22/05/2026 17:39:20 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Roles](
	[roleId] [int] IDENTITY(1,1) NOT NULL,
	[roleName] [varchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[roleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Stock]    Script Date: 22/05/2026 17:39:20 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Stock](
	[stockId] [int] IDENTITY(1,1) NOT NULL,
	[productId] [int] NOT NULL,
	[quantity] [int] NULL,
	[lastUpdated] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[stockId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[StockMutation]    Script Date: 22/05/2026 17:39:20 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[StockMutation](
	[mutationId] [int] IDENTITY(1,1) NOT NULL,
	[productId] [int] NOT NULL,
	[movementType] [varchar](10) NOT NULL,
	[quantity] [int] NOT NULL,
	[beforeStock] [int] NULL,
	[afterStock] [int] NULL,
	[reference] [varchar](100) NULL,
	[notes] [varchar](100) NULL,
	[createdDate] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[mutationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 22/05/2026 17:39:20 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[userId] [int] IDENTITY(1,1) NOT NULL,
	[username] [varchar](50) NOT NULL,
	[passwordHash] [varchar](255) NOT NULL,
	[fullName] [varchar](100) NULL,
	[email] [varchar](100) NULL,
	[roleId] [int] NOT NULL,
	[isActive] [bit] NOT NULL,
	[createdAt] [datetime] NOT NULL,
	[lastLogin] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[userId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Products] ON 

INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (5, N'M0001', N'Blue Band Margarin', N'Makanan', CAST(125000.00 AS Decimal(18, 2)), CAST(142000.00 AS Decimal(18, 2)), N'dus', N'Blue Band margarin kemasan 200 gram', 1, CAST(N'2026-03-20T17:35:34.580' AS DateTime), CAST(N'2026-03-20T17:35:34.580' AS DateTime), N'1234567890')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (7, N'B0001', N'Tepung Terigu Segitiga Biru', N'Bahan Baku', CAST(240000.00 AS Decimal(18, 2)), CAST(300000.00 AS Decimal(18, 2)), N'dus', N'Tepung terigu segitiga biru merek Bogasari', 1, CAST(N'2026-04-11T00:58:41.463' AS DateTime), CAST(N'2026-04-11T00:58:41.463' AS DateTime), N'1234567891')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (12, N'M0002', N'Belibis Saus Sambal 235ml', N'Makanan', CAST(15000.00 AS Decimal(18, 2)), CAST(18000.00 AS Decimal(18, 2)), N'pcs', N'Belibis Saus Sambal Kemasan 235ml', 1, CAST(N'2026-05-04T00:39:59.273' AS DateTime), CAST(N'2026-05-04T00:39:59.273' AS DateTime), N'1234567892')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (17, N'B0002', N'Agus Mentega Curah 10 KG', N'Bahan Baku', CAST(200000.00 AS Decimal(18, 2)), CAST(250000.00 AS Decimal(18, 2)), N'kg', N'-', 1, CAST(N'2026-05-10T23:24:42.253' AS DateTime), CAST(N'2026-05-10T23:25:25.500' AS DateTime), N'1234567894')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (18, N'M0003', N'Tisu Basah Bayi', N'Kebersihan', CAST(10000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), N'pcs', N'-', 1, CAST(N'2026-05-10T23:35:33.413' AS DateTime), CAST(N'2026-05-16T22:42:38.337' AS DateTime), N'1234567895')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (19, N'M0004', N'tes', N'Makanan', CAST(12000.00 AS Decimal(18, 2)), CAST(15000.00 AS Decimal(18, 2)), N'pcs', N'-', 1, CAST(N'2026-05-11T08:09:36.587' AS DateTime), CAST(N'2026-05-11T08:15:39.143' AS DateTime), N'1234567897')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (20, N'M0005', N'Indomie Goreng Original', N'Makanan', CAST(2800.00 AS Decimal(18, 2)), CAST(3500.00 AS Decimal(18, 2)), N'pcs', N'Mie instan goreng original', 1, CAST(N'2026-05-17T00:55:35.960' AS DateTime), CAST(N'2026-05-17T00:55:35.960' AS DateTime), N'123456798')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (21, N'M0006', N'Indomie Soto Mie', N'Makanan', CAST(2800.00 AS Decimal(18, 2)), CAST(3500.00 AS Decimal(18, 2)), N'pcs', N'Mie instan rasa soto', 1, CAST(N'2026-05-17T00:55:35.960' AS DateTime), CAST(N'2026-05-17T00:55:35.960' AS DateTime), N'123456799')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (22, N'M0007', N'Sarden ABC 155gr', N'Makanan', CAST(8500.00 AS Decimal(18, 2)), CAST(11000.00 AS Decimal(18, 2)), N'pcs', N'Sarden kaleng ukuran 155 gram', 1, CAST(N'2026-05-17T00:55:35.960' AS DateTime), CAST(N'2026-05-17T00:55:35.960' AS DateTime), N'123456800')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (23, N'M0008', N'Kecap Manis Bango 275ml', N'Makanan', CAST(16000.00 AS Decimal(18, 2)), CAST(19000.00 AS Decimal(18, 2)), N'pcs', N'Kecap manis kemasan botol 275 ml', 1, CAST(N'2026-05-17T00:55:35.960' AS DateTime), CAST(N'2026-05-17T00:55:35.960' AS DateTime), N'123456801')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (24, N'M0009', N'Saus Tomat ABC 335ml', N'Makanan', CAST(10500.00 AS Decimal(18, 2)), CAST(13000.00 AS Decimal(18, 2)), N'pcs', N'Saus tomat kemasan botol 335 ml', 1, CAST(N'2026-05-17T00:55:35.960' AS DateTime), CAST(N'2026-05-17T00:55:35.960' AS DateTime), N'123456802')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (25, N'M0010', N'Minyak Goreng 1 Liter', N'Makanan', CAST(14500.00 AS Decimal(18, 2)), CAST(17000.00 AS Decimal(18, 2)), N'pcs', N'Minyak goreng kemasan 1 liter', 1, CAST(N'2026-05-17T00:55:35.960' AS DateTime), CAST(N'2026-05-17T00:55:35.960' AS DateTime), N'123456803')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (26, N'M0011', N'Gula Pasir 1 KG', N'Makanan', CAST(15000.00 AS Decimal(18, 2)), CAST(18000.00 AS Decimal(18, 2)), N'kg', N'Gula pasir kemasan 1 kilogram', 1, CAST(N'2026-05-17T00:55:35.960' AS DateTime), CAST(N'2026-05-17T00:55:35.960' AS DateTime), N'123456804')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (27, N'M0012', N'Garam Dapur 500gr', N'Makanan', CAST(3500.00 AS Decimal(18, 2)), CAST(5000.00 AS Decimal(18, 2)), N'pcs', N'Garam dapur kemasan 500 gram', 1, CAST(N'2026-05-17T00:55:35.960' AS DateTime), CAST(N'2026-05-17T00:55:35.960' AS DateTime), N'123456805')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (28, N'M0013', N'Tepung Terigu 1 KG', N'Bahan Baku', CAST(9500.00 AS Decimal(18, 2)), CAST(12000.00 AS Decimal(18, 2)), N'kg', N'Tepung terigu kemasan 1 kilogram', 1, CAST(N'2026-05-17T00:55:35.960' AS DateTime), CAST(N'2026-05-17T00:55:35.960' AS DateTime), N'123456806')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (29, N'M0014', N'Telur Ayam 1 KG', N'Bahan Baku', CAST(26000.00 AS Decimal(18, 2)), CAST(30000.00 AS Decimal(18, 2)), N'kg', N'Telur ayam curah per kilogram', 1, CAST(N'2026-05-17T00:55:35.960' AS DateTime), CAST(N'2026-05-17T00:55:35.960' AS DateTime), N'123456807')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (30, N'M0015', N'Beras Ramos 5 KG', N'Makanan', CAST(62000.00 AS Decimal(18, 2)), CAST(70000.00 AS Decimal(18, 2)), N'pcs', N'Beras ramos kemasan 5 kilogram', 1, CAST(N'2026-05-17T00:55:35.960' AS DateTime), CAST(N'2026-05-17T00:55:35.960' AS DateTime), N'123456808')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (31, N'M0016', N'Kopi Kapal Api 165gr', N'Minuman', CAST(13500.00 AS Decimal(18, 2)), CAST(16000.00 AS Decimal(18, 2)), N'pcs', N'Kopi bubuk kemasan 165 gram', 1, CAST(N'2026-05-17T00:55:35.960' AS DateTime), CAST(N'2026-05-17T00:55:35.960' AS DateTime), N'123456809')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (32, N'M0017', N'Teh Celup Sariwangi', N'Minuman', CAST(7500.00 AS Decimal(18, 2)), CAST(9500.00 AS Decimal(18, 2)), N'pcs', N'Teh celup isi 25 kantong', 1, CAST(N'2026-05-17T00:55:35.960' AS DateTime), CAST(N'2026-05-17T00:55:35.960' AS DateTime), N'123456810')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (33, N'M0018', N'Susu UHT Ultra 1 Liter', N'Minuman', CAST(17000.00 AS Decimal(18, 2)), CAST(21000.00 AS Decimal(18, 2)), N'pcs', N'Susu UHT full cream kemasan 1 liter', 1, CAST(N'2026-05-17T00:55:35.960' AS DateTime), CAST(N'2026-05-17T00:55:35.960' AS DateTime), N'123456811')
INSERT [dbo].[Products] ([productId], [productCode], [productName], [categoryId], [costPrice], [sellingPrice], [unit], [description], [isActive], [createdDate], [modifiedDate], [Barcode]) VALUES (34, N'M0019', N'Air Mineral 600ml', N'Minuman', CAST(2500.00 AS Decimal(18, 2)), CAST(4000.00 AS Decimal(18, 2)), N'pcs', N'Air mineral botol ukuran 600 ml', 1, CAST(N'2026-05-17T00:55:35.960' AS DateTime), CAST(N'2026-05-17T00:55:35.960' AS DateTime), N'123456812')
SET IDENTITY_INSERT [dbo].[Products] OFF
GO
SET IDENTITY_INSERT [dbo].[Roles] ON 

INSERT [dbo].[Roles] ([roleId], [roleName]) VALUES (1, N'Admin')
INSERT [dbo].[Roles] ([roleId], [roleName]) VALUES (2, N'Owner')
INSERT [dbo].[Roles] ([roleId], [roleName]) VALUES (3, N'Staff Gudang')
SET IDENTITY_INSERT [dbo].[Roles] OFF
GO
SET IDENTITY_INSERT [dbo].[Stock] ON 

INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (1, 5, 487, CAST(N'2026-03-20T17:35:34.583' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (2, 7, 500, CAST(N'2026-04-11T00:58:41.503' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (7, 12, 3000, CAST(N'2026-05-04T00:39:59.447' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (12, 17, 2000, CAST(N'2026-05-10T23:24:42.267' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (13, 18, 250, CAST(N'2026-05-10T23:35:33.420' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (14, 19, 10000, CAST(N'2026-05-11T08:09:36.683' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (15, 20, 120, CAST(N'2026-05-17T00:59:23.467' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (16, 21, 150, CAST(N'2026-05-17T00:59:23.467' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (17, 22, 80, CAST(N'2026-05-17T00:59:23.467' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (18, 23, 65, CAST(N'2026-05-17T00:59:23.467' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (19, 24, 90, CAST(N'2026-05-17T00:59:23.467' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (20, 25, 200, CAST(N'2026-05-17T00:59:23.467' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (21, 26, 175, CAST(N'2026-05-17T00:59:23.467' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (22, 27, 300, CAST(N'2026-05-17T00:59:23.467' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (23, 28, 140, CAST(N'2026-05-17T00:59:23.467' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (24, 29, 60, CAST(N'2026-05-17T00:59:23.467' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (25, 30, 45, CAST(N'2026-05-17T00:59:23.467' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (26, 31, 110, CAST(N'2026-05-17T00:59:23.467' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (27, 32, 130, CAST(N'2026-05-17T00:59:23.467' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (28, 33, 95, CAST(N'2026-05-17T00:59:23.467' AS DateTime))
INSERT [dbo].[Stock] ([stockId], [productId], [quantity], [lastUpdated]) VALUES (29, 34, 250, CAST(N'2026-05-17T00:59:23.467' AS DateTime))
SET IDENTITY_INSERT [dbo].[Stock] OFF
GO
SET IDENTITY_INSERT [dbo].[StockMutation] ON 

INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (3, 5, N'OUT', 1, 9998, 9997, N'-', N'transaksi 444', CAST(N'2026-03-23T18:08:25.917' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (4, 5, N'OUT', 1, 9997, 9996, N'-', N'3132', CAST(N'2026-03-24T17:28:19.757' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (5, 5, N'IN', 1, 9996, 9997, N'-', N'4243', CAST(N'2026-03-24T17:32:29.533' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (6, 5, N'IN', 1, 9997, 9998, N'-', N'3132', CAST(N'2026-03-24T17:37:25.257' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (7, 5, N'IN', 1, 9998, 9999, N'-', N'34244', CAST(N'2026-03-24T17:38:19.980' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (8, 5, N'IN', 1, 9999, 10000, N'-', N'3424', CAST(N'2026-03-24T17:59:37.753' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (9, 5, N'OUT', 10, 10000, 9990, N'ts12345', N'43344', CAST(N'2026-03-25T12:08:06.023' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (10, 5, N'OUT', 1, 9990, 9989, N'', N'', CAST(N'2026-03-25T20:55:20.033' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (11, 5, N'OUT', 1, 9989, 9988, N'-', N'-', CAST(N'2026-04-08T19:26:29.870' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (12, 5, N'OUT', 1, 9988, 9987, N'-', N'-', CAST(N'2026-04-08T19:28:07.500' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (13, 5, N'OUT', 4, 3, -1, N'-', N'debug', CAST(N'2026-04-13T11:22:15.113' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (14, 5, N'OUT', 2, 3, 1, N'-', N'-', CAST(N'2026-04-14T13:28:34.447' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (15, 5, N'OUT', 5, 3, -2, N'-', N'-', CAST(N'2026-04-14T13:30:02.353' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (16, 5, N'IN', 100, 3, 103, N'-', N'-', CAST(N'2026-04-14T13:30:44.487' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (17, 5, N'IN', 100, 3, 103, N'-', N'-', CAST(N'2026-04-14T13:31:20.833' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (18, 5, N'IN', 100, 103, 203, N'-', N'-', CAST(N'2026-04-14T13:51:05.733' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (19, 5, N'IN', 9797, 203, 10000, N'-', N'-', CAST(N'2026-04-14T13:56:24.147' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (20, 5, N'OUT', 1000, 10000, 9000, N'-', N'-', CAST(N'2026-04-14T13:57:16.220' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (21, 5, N'OUT', 1000, 9000, 8000, N'-', N'tes bug', CAST(N'2026-04-14T14:03:20.043' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (22, 5, N'OUT', 1, 8000, 7999, N'', N'', CAST(N'2026-04-14T14:04:48.217' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (23, 5, N'OUT', 7000, 7999, 999, N'-', N'-', CAST(N'2026-04-14T14:05:14.373' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (24, 5, N'OUT', 500, 999, 499, N'-', N'-', CAST(N'2026-04-14T14:06:08.027' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (25, 5, N'OUT', 1, 499, 498, N'-', N'-', CAST(N'2026-04-18T21:46:41.507' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (26, 5, N'OUT', 1, 498, 497, N'-', N'-', CAST(N'2026-04-20T20:10:38.800' AS DateTime))
INSERT [dbo].[StockMutation] ([mutationId], [productId], [movementType], [quantity], [beforeStock], [afterStock], [reference], [notes], [createdDate]) VALUES (27, 5, N'OUT', 10, 497, 487, N'-', N'Transaksi 550', CAST(N'2026-05-10T23:28:01.967' AS DateTime))
SET IDENTITY_INSERT [dbo].[StockMutation] OFF
GO
SET IDENTITY_INSERT [dbo].[Users] ON 

INSERT [dbo].[Users] ([userId], [username], [passwordHash], [fullName], [email], [roleId], [isActive], [createdAt], [lastLogin]) VALUES (1, N'admin', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Administrator', N'admin@gmail.com', 1, 1, CAST(N'2026-05-09T01:03:51.723' AS DateTime), CAST(N'2026-05-09T01:07:18.750' AS DateTime))
INSERT [dbo].[Users] ([userId], [username], [passwordHash], [fullName], [email], [roleId], [isActive], [createdAt], [lastLogin]) VALUES (4, N'akusukavisprog', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Agus', N'agus@admin.com', 1, 1, CAST(N'2026-05-09T01:42:32.757' AS DateTime), CAST(N'2026-05-22T14:28:42.760' AS DateTime))
INSERT [dbo].[Users] ([userId], [username], [passwordHash], [fullName], [email], [roleId], [isActive], [createdAt], [lastLogin]) VALUES (5, N'akubencidatnal', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Agus Mustafa', N'agus@owner.com', 2, 1, CAST(N'2026-05-09T01:53:03.657' AS DateTime), CAST(N'2026-05-22T17:08:47.780' AS DateTime))
INSERT [dbo].[Users] ([userId], [username], [passwordHash], [fullName], [email], [roleId], [isActive], [createdAt], [lastLogin]) VALUES (6, N'staffdemo', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Staff Demo', N'staff@demo.com', 3, 1, CAST(N'2026-05-09T01:56:04.443' AS DateTime), CAST(N'2026-05-22T15:26:50.253' AS DateTime))
SET IDENTITY_INSERT [dbo].[Users] OFF
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Products__C2068389ACB8FCAF]    Script Date: 22/05/2026 17:39:20 ******/
ALTER TABLE [dbo].[Products] ADD UNIQUE NONCLUSTERED 
(
	[productCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Roles__B1947861EA46CDA7]    Script Date: 22/05/2026 17:39:20 ******/
ALTER TABLE [dbo].[Roles] ADD UNIQUE NONCLUSTERED 
(
	[roleName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_Stock_Product]    Script Date: 22/05/2026 17:39:20 ******/
ALTER TABLE [dbo].[Stock] ADD  CONSTRAINT [UQ_Stock_Product] UNIQUE NONCLUSTERED 
(
	[productId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Users__F3DBC572AFF95A4D]    Script Date: 22/05/2026 17:39:20 ******/
ALTER TABLE [dbo].[Users] ADD UNIQUE NONCLUSTERED 
(
	[username] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Products] ADD  DEFAULT ((1)) FOR [isActive]
GO
ALTER TABLE [dbo].[Products] ADD  DEFAULT (getdate()) FOR [createdDate]
GO
ALTER TABLE [dbo].[Products] ADD  DEFAULT ('') FOR [Barcode]
GO
ALTER TABLE [dbo].[Stock] ADD  DEFAULT ((0)) FOR [quantity]
GO
ALTER TABLE [dbo].[Stock] ADD  DEFAULT (getdate()) FOR [lastUpdated]
GO
ALTER TABLE [dbo].[StockMutation] ADD  DEFAULT (getdate()) FOR [createdDate]
GO
ALTER TABLE [dbo].[Users] ADD  DEFAULT ((1)) FOR [isActive]
GO
ALTER TABLE [dbo].[Users] ADD  DEFAULT (getdate()) FOR [createdAt]
GO
ALTER TABLE [dbo].[Stock]  WITH CHECK ADD  CONSTRAINT [FK_Stock_Product] FOREIGN KEY([productId])
REFERENCES [dbo].[Products] ([productId])
GO
ALTER TABLE [dbo].[Stock] CHECK CONSTRAINT [FK_Stock_Product]
GO
ALTER TABLE [dbo].[StockMutation]  WITH CHECK ADD FOREIGN KEY([productId])
REFERENCES [dbo].[Products] ([productId])
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [FK_Users_Roles] FOREIGN KEY([roleId])
REFERENCES [dbo].[Roles] ([roleId])
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [FK_Users_Roles]
GO
USE [master]
GO
ALTER DATABASE [StockEase_Part1] SET  READ_WRITE 
GO
