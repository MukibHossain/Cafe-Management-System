-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: May 08, 2026 at 10:54 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.0.30

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `dailycupdb`
--

-- --------------------------------------------------------

--
-- Table structure for table `inventories`
--

CREATE TABLE `inventories` (
  `Id` int(11) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `CurrentStock` decimal(18,2) NOT NULL,
  `LowStockThreshold` decimal(18,2) NOT NULL,
  `Unit` varchar(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `inventories`
--

INSERT INTO `inventories` (`Id`, `Name`, `CurrentStock`, `LowStockThreshold`, `Unit`) VALUES
(1, 'Coffee Beans', 2.10, 2.00, 'kg'),
(2, 'Milk', 20.00, 5.00, 'L'),
(3, 'Sugar', 5.00, 1.00, 'kg');

-- --------------------------------------------------------

--
-- Table structure for table `orderdetails`
--

CREATE TABLE `orderdetails` (
  `Id` int(11) NOT NULL,
  `OrderId` int(11) NOT NULL,
  `ProductId` int(11) NOT NULL,
  `Quantity` int(11) NOT NULL,
  `UnitPrice` decimal(18,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `orderdetails`
--

INSERT INTO `orderdetails` (`Id`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`) VALUES
(1, 1, 4, 1, 4.00),
(2, 1, 1, 1, 3.50),
(3, 1, 2, 1, 4.50),
(4, 2, 5, 1, 5.50),
(5, 2, 2, 1, 4.50),
(6, 2, 4, 1, 4.00),
(7, 3, 4, 1, 50.00),
(8, 3, 11, 1, 50.00),
(9, 4, 2, 1, 4.50),
(10, 4, 7, 1, 4.00),
(11, 5, 2, 1, 4.50),
(12, 6, 11, 1, 50.00),
(13, 7, 8, 1, 4.75),
(14, 7, 2, 1, 4.50),
(15, 8, 7, 3, 4.00),
(16, 8, 11, 1, 50.00);

-- --------------------------------------------------------

--
-- Table structure for table `orders`
--

CREATE TABLE `orders` (
  `Id` int(11) NOT NULL,
  `UserId` int(11) NOT NULL,
  `OrderDate` datetime(6) NOT NULL,
  `TotalAmount` decimal(18,2) NOT NULL,
  `Status` int(11) NOT NULL,
  `PaymentStatus` tinyint(1) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `orders`
--

INSERT INTO `orders` (`Id`, `UserId`, `OrderDate`, `TotalAmount`, `Status`, `PaymentStatus`) VALUES
(1, 2, '2026-03-25 13:27:13.112680', 12.00, 0, 1),
(2, 3, '2026-03-25 18:39:06.716193', 14.00, 3, 1),
(3, 5, '2026-05-08 19:26:39.957736', 100.00, 0, 1),
(4, 5, '2026-05-08 19:37:41.941380', 8.50, 1, 1),
(5, 7, '2026-05-08 19:54:54.163506', 4.50, 0, 1),
(6, 5, '2026-05-08 20:05:31.885902', 50.00, 1, 1),
(7, 5, '2026-05-08 20:10:33.323079', 9.25, 3, 1),
(8, 5, '2026-05-08 20:27:57.748674', 62.00, 2, 1);

-- --------------------------------------------------------

--
-- Table structure for table `products`
--

CREATE TABLE `products` (
  `Id` int(11) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Description` varchar(500) NOT NULL,
  `Price` decimal(18,2) NOT NULL,
  `ImageUrl` varchar(255) NOT NULL,
  `IsAvailable` tinyint(1) NOT NULL,
  `Category` varchar(50) NOT NULL DEFAULT ''
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `products`
--

INSERT INTO `products` (`Id`, `Name`, `Description`, `Price`, `ImageUrl`, `IsAvailable`, `Category`) VALUES
(1, 'Espresso', 'Strong and bold classic espresso shot, the heart of every great coffee drink.', 3.50, '/images/drinks.jpg', 1, 'Drinks'),
(2, 'Latte', 'Smooth espresso with steamed milk and velvety microfoam on top.', 4.50, '/images/hero-cafe.jpg', 1, 'Coffee'),
(3, 'Croissant', 'Buttery, flaky pastry baked fresh every morning.', 2.75, '/images/snacks.jpg', 1, 'Pastries'),
(4, 'Cappuccino', 'Espresso with equal parts steamed milk and milk foam.', 4.00, '/images/drinks.jpg', 1, 'Coffee'),
(5, 'Iced Matcha', 'Premium Japanese matcha with cold oat milk.', 5.50, '/images/drinks.jpg', 1, 'Cold Drinks'),
(6, 'Blueberry Muffin', 'Moist muffin loaded with juicy blueberries.', 3.25, '/images/snacks.jpg', 1, 'Pastries'),
(7, 'Iced Americano', 'Espresso shots over ice with cold water — smooth and refreshing.', 4.00, '/images/drinks.jpg', 1, 'Cold Drinks'),
(8, 'Chai Latte', 'Spiced black tea with steamed milk and honey.', 4.75, '/images/drinks.jpg', 1, 'Tea'),
(9, 'Fruit Juice', 'Fresh fruit juice made daily.', 7.00, '/images/drinks.jpg', 1, 'Cold Drinks'),
(10, 'Mocha', 'Espresso with chocolate and steamed milk.', 5.00, '/images/hero-cafe.jpg', 1, 'Coffee'),
(11, 'Cheesecake', 'Creamy New York style cheesecake.', 6.50, '/images/snacks.jpg', 1, 'Pastries'),
(12, 'Cold Brew', 'Slow-steeped cold brew coffee, smooth and rich.', 4.50, '/images/drinks.jpg', 1, 'Cold Drinks');

-- --------------------------------------------------------

--
-- Table structure for table `reviews`
--

CREATE TABLE `reviews` (
  `Id` int(11) NOT NULL,
  `ProductId` int(11) NOT NULL,
  `UserId` int(11) NOT NULL,
  `OrderId` int(11) NOT NULL,
  `Rating` int(11) NOT NULL,
  `Comment` longtext NOT NULL,
  `CreatedAt` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `reviews`
--

INSERT INTO `reviews` (`Id`, `ProductId`, `UserId`, `OrderId`, `Rating`, `Comment`, `CreatedAt`) VALUES
(1, 5, 3, 2, 5, 'Good ', '2026-05-08 20:51:25.032749');

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `Id` int(11) NOT NULL,
  `Username` varchar(100) NOT NULL,
  `PasswordHash` longtext NOT NULL,
  `Role` int(11) NOT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `FavoriteProductId` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`Id`, `Username`, `PasswordHash`, `Role`, `CreatedAt`, `FavoriteProductId`) VALUES
(1, 'admin', '$2a$11$GeqLG1.O/CRnbuvzJymXd.LuiSFzIXTKMB7oRg1o4BQlinGkgd.t.', 2, '2026-05-08 18:20:48.000000', NULL),
(2, 'customer1', '$2a$11$LYWR.zQB4i3Sd.UVNef.9OsP4Ofv4b9FE3i9200cmTEdDPhI14n8C', 0, '2026-03-25 13:23:49.267449', NULL),
(3, 'Sadia', '$2a$11$QEO0tAWAyBzDjRjkwQ3UG.MVwFRekuzBKyc5QF2EnSVZd7lCGoqWG', 0, '2026-03-25 14:15:05.864326', NULL),
(5, 'Jack', '$2a$11$ybMi.sxsCIIpKCcijtiTJuykZMRU281ZOm7GLWGFEgbpK3JDKtVuW', 0, '2026-05-08 18:31:39.244766', 8),
(6, 'Manager', '$2a$11$GqB1iolUnn7CA1zDpyhbbeEs46UYeCUXQcDFSwsYCvIcWijs4vU3.', 1, '2026-05-08 19:03:38.329850', NULL),
(7, 'testcustomer', '$2a$11$27G1dCsDWQzkubu6m8CDtOOgJvzdNKS/Dmr2/4WMmgNWyR1Q8FKAO', 0, '2026-05-08 19:52:23.780659', 8),
(8, 'Rose', '$2a$11$uMCGOQSgsUG8UeUWStHC.u7M2CtToPl.jxQVsmct/n7HQAatU9Pk6', 0, '2026-05-08 20:25:28.775622', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `__efmigrationshistory`
--

CREATE TABLE `__efmigrationshistory` (
  `MigrationId` varchar(150) NOT NULL,
  `ProductVersion` varchar(32) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `__efmigrationshistory`
--

INSERT INTO `__efmigrationshistory` (`MigrationId`, `ProductVersion`) VALUES
('20260325073602_InitialCreate', '8.0.2'),
('20260325131135_AddProductCategory', '8.0.2'),
('20260325131614_SeedMoreProducts', '8.0.2'),
('20260325135326_AddReviews', '8.0.2'),
('20260508182050_AddFavoriteProduct', '8.0.2');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `inventories`
--
ALTER TABLE `inventories`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `orderdetails`
--
ALTER TABLE `orderdetails`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_OrderDetails_OrderId` (`OrderId`),
  ADD KEY `IX_OrderDetails_ProductId` (`ProductId`);

--
-- Indexes for table `orders`
--
ALTER TABLE `orders`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_Orders_UserId` (`UserId`);

--
-- Indexes for table `products`
--
ALTER TABLE `products`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `reviews`
--
ALTER TABLE `reviews`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_Reviews_ProductId` (`ProductId`),
  ADD KEY `IX_Reviews_UserId` (`UserId`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_Users_FavoriteProductId` (`FavoriteProductId`);

--
-- Indexes for table `__efmigrationshistory`
--
ALTER TABLE `__efmigrationshistory`
  ADD PRIMARY KEY (`MigrationId`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `inventories`
--
ALTER TABLE `inventories`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `orderdetails`
--
ALTER TABLE `orderdetails`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=17;

--
-- AUTO_INCREMENT for table `orders`
--
ALTER TABLE `orders`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT for table `products`
--
ALTER TABLE `products`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=12;

--
-- AUTO_INCREMENT for table `reviews`
--
ALTER TABLE `reviews`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `orderdetails`
--
ALTER TABLE `orderdetails`
  ADD CONSTRAINT `FK_OrderDetails_Orders_OrderId` FOREIGN KEY (`OrderId`) REFERENCES `orders` (`Id`) ON DELETE CASCADE,
  ADD CONSTRAINT `FK_OrderDetails_Products_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `products` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `orders`
--
ALTER TABLE `orders`
  ADD CONSTRAINT `FK_Orders_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `users` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `reviews`
--
ALTER TABLE `reviews`
  ADD CONSTRAINT `FK_Reviews_Products_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `products` (`Id`) ON DELETE CASCADE,
  ADD CONSTRAINT `FK_Reviews_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `users` (`Id`) ON DELETE CASCADE;

--
-- Constraints for table `users`
--
ALTER TABLE `users`
  ADD CONSTRAINT `FK_Users_Products_FavoriteProductId` FOREIGN KEY (`FavoriteProductId`) REFERENCES `products` (`Id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
