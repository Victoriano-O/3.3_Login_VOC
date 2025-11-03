create database Login;
use Login;


create table usuarios(
id int auto_increment primary key,
firstname varchar(30),
lastname varchar(30),
email varchar(100) unique,
usuario varchar(30) unique,
contrasena varchar(100)
);
select * from usuarios;


ALTER TABLE usuarios 
RENAME COLUMN contrasena TO password_hash;

ALTER TABLE usuarios 
ADD COLUMN password_salt VARCHAR(255);
