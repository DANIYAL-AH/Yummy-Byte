CREATE DATABASE YummyByte;

USE YummyByte;

-- Users Table
CREATE TABLE Users (
    UserID INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    UserType NVARCHAR(50) NOT NULL,
    Name NVARCHAR(100),
    Email NVARCHAR(100) UNIQUE,
    Phone NVARCHAR(15) UNIQUE,
    Password NVARCHAR(255),
    CreatedAt DATETIME DEFAULT GETDATE()
);

INSERT INTO Users (UserType, Name, Email, Phone, Password)
VALUES ('Admin', 'Daniel', 'Daniel@example.com', '1234567890', 'pass123');

-- Dishes Table
CREATE TABLE Dishes (
    DishID INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100),
    Description TEXT,
    Price DECIMAL(10,2),
    Availability BIT DEFAULT 1
);

-- Orders Table
CREATE TABLE Orders (
    OrderID INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    CustomerID INT,
    StaffID INT,
    DeliveryPartnerID INT,
    Status NVARCHAR(50),
    TotalAmount DECIMAL(10,2),
    OrderDate DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CustomerID) REFERENCES Users(UserID),
    FOREIGN KEY (StaffID) REFERENCES Users(UserID),
    FOREIGN KEY (DeliveryPartnerID) REFERENCES Users(UserID)
);


-- OrderDetails Table
CREATE TABLE OrderDetails (
    OrderDetailID INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    OrderID INT,
    DishID INT,
    Quantity INT,
    Price DECIMAL(10,2),
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    FOREIGN KEY (DishID) REFERENCES Dishes(DishID)
);

INSERT INTO OrderDetails (OrderID, DishID, Quantity, Price)
VALUES (1, 1, 2, 299.99);

-- Cart Table
CREATE TABLE Cart (
    CartID INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    CustomerID INT,
    DishID INT,
    Quantity INT,
    AddedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CustomerID) REFERENCES Users(UserID),
    FOREIGN KEY (DishID) REFERENCES Dishes(DishID)
);

-- DeliveryAssignments Table
CREATE TABLE DeliveryAssignments (
    AssignmentID INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    StaffID INT NOT NULL,              -- Staff who assigns
    DeliveryPartnerID INT NOT NULL,    -- Delivery partner who receives
    OrderID INT NOT NULL,              -- Which order is being assigned
    AssignedAt DATETIME DEFAULT GETDATE(), -- When the assignment was made
    Status NVARCHAR(50) DEFAULT 'Assigned', -- Status like 'Assigned', 'Picked Up', 'Delivered'
    Notes TEXT,                        -- Optional notes or instructions
    FOREIGN KEY (StaffID) REFERENCES Users(UserID),
    FOREIGN KEY (DeliveryPartnerID) REFERENCES Users(UserID),
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID)
);
INSERT INTO DeliveryAssignments (StaffID, DeliveryPartnerID, OrderID, AssignedAt, Status, Notes)
VALUES (3, 1002, 1, GETDATE(), 'Assigned', 'Handle with care');
SELECT * FROM DeliveryAssignments

INSERT INTO Orders (CustomerID, StaffID, DeliveryPartnerID, Status, TotalAmount, OrderDate)
VALUES (1, 2, 3, 'Pending', 2499.99, '2025-04-23 10:30:00');


INSERT INTO Dishes (Name, Description, Price)
VALUES ('Chicken Biryani', 'Aromatic rice cooked with chicken and spices', 850.00);

-- Feedback Table
CREATE TABLE Feedback (
    FeedbackID INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    CustomerID INT,
    OrderID INT,
    Comments TEXT,
    Rating INT CHECK (Rating BETWEEN 1 AND 5),
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (CustomerID) REFERENCES Users(UserID),
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID)
);

INSERT INTO Feedback (CustomerID, OrderID, Comments, Rating)
VALUES (1, 1, 'The food was great and delivered on time!', 5);


SELECT * FROM Users


SELECT * FROM Orders 
SELECT * FROM OrderDetails
SELECT * FROM Dishes 
SELECT * FROM Cart

SELECT 
    O.OrderID,
    D.Name AS DishName,
    O.TotalAmount AS TotalPrice,
    O.Status
FROM 
    Orders O
JOIN 
    OrderDetails OD ON O.OrderID = OD.OrderID
JOIN 
    Dishes D ON OD.DishID = D.DishID
WHERE 
    O.Status != 'Delivered';


	SELECT DishID, Name, Description, Price, 'Available' AS Status FROM Dishes WHERE Availability = 1