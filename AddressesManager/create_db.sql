CREATE TABLE table_persons
(
    id   INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    name TEXT
);

CREATE TABLE table_addresses
(
    id      INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    address TEXT
);

CREATE TABLE table_persons_addresses
(
    id         INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    person_id  INT     NOT NULL,
    address_id INT     NOT NULL,
    FOREIGN KEY (person_id) REFERENCES table_persons (id),
    FOREIGN KEY (address_id) REFERENCES table_addresses (id)
);

CREATE VIEW view_address AS
SELECT table_persons_addresses.id AS 'id',
       table_persons.name AS 'name',
       table_addresses.address AS 'address'
FROM table_persons_addresses
         JOIN table_persons
              ON table_persons_addresses.person_id = table_persons.id
         JOIN table_addresses
              ON table_persons_addresses.address_id = table_addresses.id;