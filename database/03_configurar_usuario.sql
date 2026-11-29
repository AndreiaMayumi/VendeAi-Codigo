CREATE USER IF NOT EXISTS 'vendeai_app'@'localhost'
IDENTIFIED BY 'SUBSTITUA_POR_SUA_SENHA';

GRANT SELECT, INSERT, UPDATE, DELETE
ON vendeai.*
TO 'vendeai_app'@'localhost';

SHOW GRANTS FOR 'vendeai_app'@'localhost';