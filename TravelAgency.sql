CREATE DATABASE IF NOT EXISTS travel_agency;
USE travel_agency;

-- crearea tabelelor client
CREATE TABLE clients (
    client_id INT AUTO_INCREMENT PRIMARY KEY,
    first_name VARCHAR(50) NOT NULL,
    last_name VARCHAR(50) NOT NULL,
    email VARCHAR(100) UNIQUE,
    phone VARCHAR(20),
    registration_date DATE DEFAULT (CURRENT_DATE) );
    
    
-- crearea tabelelor de destinații

CREATE TABLE destinations (
    destination_id INT AUTO_INCREMENT PRIMARY KEY,
    country VARCHAR(50) NOT NULL,
    city VARCHAR(50) NOT NULL,
    description TEXT,
    average_price DECIMAL(10,2) CHECK (average_price > 0)
);


-- crearea tabelelor de tururi
CREATE TABLE tours (
    tour_id INT AUTO_INCREMENT PRIMARY KEY,
    destination_id INT NOT NULL,
    name VARCHAR(100) NOT NULL,
    start_date DATE NOT NULL,
    end_date DATE NOT NULL,
    price DECIMAL(10,2) NOT NULL CHECK (price > 0),
    available_seats INT NOT NULL CHECK (available_seats >= 0),
    FOREIGN KEY (destination_id) REFERENCES destinations(destination_id),
    CONSTRAINT date_check CHECK (end_date > start_date)
);

-- crearea tabelelor de rezervări 


CREATE TABLE bookings (
    booking_id INT AUTO_INCREMENT PRIMARY KEY,
    client_id INT NOT NULL,
    tour_id INT NOT NULL,
    booking_date DATETIME DEFAULT CURRENT_TIMESTAMP,
    status ENUM('Pending', 'Confirmed', 'Cancelled') DEFAULT 'Pending',
    payment_amount DECIMAL(10,2),
    FOREIGN KEY (client_id) REFERENCES clients(client_id),
    FOREIGN KEY (tour_id) REFERENCES tours(tour_id)
);



-- crearea tabelelor de plăți 
CREATE TABLE payments (
    payment_id INT AUTO_INCREMENT PRIMARY KEY,
    booking_id INT NOT NULL,
    amount DECIMAL(10,2) NOT NULL,
    payment_date DATETIME DEFAULT CURRENT_TIMESTAMP,
    method ENUM('Cash', 'Credit Card', 'Bank Transfer'),
    FOREIGN KEY (booking_id) REFERENCES bookings(booking_id)
);



INSERT INTO clients (first_name, last_name, email, phone) VALUES
('Ion', 'Popescu', 'ion.popescu@example.com', '0721123456'),
('Maria', 'Ionescu', 'maria.ionescu@example.com', '0732987654'),
('Andrei', 'Popa', 'andrei.popa@example.com', '0744112233'),
('Elena', 'Constantinescu', 'elena.constantinescu@example.com', '0755667788'),
('Mihai', 'Stanescu', 'mihai.stanescu@example.com', '0766998877');

INSERT INTO destinations (country, city, description, average_price) VALUES
('Franta', 'Paris', 'Orasul dragostei si al luminilor', 1200.00),
('Italia', 'Roma', 'Orasul etern cu istorie bogata', 1100.00),
('Spania', 'Barcelona', 'Arhitectura frumoasa si plaje', 950.00),
('Romania', 'Brasov', 'Inima Transilvaniei cu munti impresionanti', 800.00),
('Grecia', 'Santorini', 'Insula cu privelisti spectaculoase', 1300.00),
('Croatia', 'Dubrovnik', 'Perla Adriaticului', 1000.00);

INSERT INTO tours (destination_id, name, start_date, end_date, price, available_seats) VALUES
(1, 'Vacanta Romantica in Paris', '2023-06-01', '2023-06-07', 1150.00, 15),
(2, 'Tur Istoric in Roma', '2023-07-15', '2023-07-22', 1050.00, 20),
(3, 'Vacanta de Vara in Barcelona', '2023-08-10', '2023-08-17', 900.00, 10),
(4, 'Weekend in Brasov', '2023-05-20', '2023-05-22', 500.00, 25),
(5, 'Santorini - Vacanta de vis', '2023-07-01', '2023-07-08', 1250.00, 12),
(6, 'Croaziera in Dubrovnik', '2023-08-15', '2023-08-22', 950.00, 18),
(4, 'Turul Castelului Bran', '2023-06-10', '2023-06-12', 450.00, 30),
(1, 'Parisul by Night', '2023-09-01', '2023-09-08', 1100.00, 8);