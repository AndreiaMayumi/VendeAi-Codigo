-- Apenas para desenvolvimento local. Não usar em produção.
USE vendeai;
INSERT INTO usuarios (nome,email,senha_hash,ativo)
VALUES ('Usuário de teste','teste@vendeai.com','$2y$12$k4bL3PohKE8VmDorYgZPIuZal2ANdjjPzr7pAju9qDq44UKuGuu.u',TRUE)
ON DUPLICATE KEY UPDATE email=email;
