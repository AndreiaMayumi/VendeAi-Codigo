USE vendeai;

CREATE TABLE IF NOT EXISTS produtos (
    id_produto INT AUTO_INCREMENT PRIMARY KEY,
    codigo_sku VARCHAR(100) NOT NULL UNIQUE,
    nome VARCHAR(150) NOT NULL,
    descricao TEXT,
    categoria ENUM(
        'Roupas',
        'Cosmeticos',
        'Acessorios'
    ) NOT NULL,
    marca VARCHAR(100),
    imagem TEXT,
    status ENUM('Ativo', 'Inativo')
        NOT NULL DEFAULT 'Ativo'
);

CREATE TABLE IF NOT EXISTS produto_variacoes (
    id_variacao INT AUTO_INCREMENT PRIMARY KEY,
    id_produto INT NOT NULL,
    codigo_sku VARCHAR(100) UNIQUE,
    cor VARCHAR(50),
    tamanho VARCHAR(50),
    descricao TEXT,
    imagem TEXT,
    status ENUM('Ativo', 'Inativo')
        NOT NULL DEFAULT 'Ativo',

    UNIQUE (id_produto, id_variacao),

    FOREIGN KEY (id_produto)
        REFERENCES produtos(id_produto)
        ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS produto_modalidades (
    id_modalidade INT AUTO_INCREMENT PRIMARY KEY,
    id_produto INT NOT NULL,
    id_variacao INT,

    modalidade ENUM(
        'Varejo',
        'Atacado',
        'Pacote',
        'Lote'
    ) NOT NULL,

    quantidade_minima_venda INT NOT NULL,
    preco_venda DECIMAL(12,2) NOT NULL,
    preco_custo DECIMAL(12,2),

    status ENUM('Ativo', 'Inativo')
        NOT NULL DEFAULT 'Ativo',

    escopo_variacao INT GENERATED ALWAYS AS
        (IFNULL(id_variacao, 0)) STORED,

    UNIQUE (id_produto, escopo_variacao, modalidade),

    CHECK (quantidade_minima_venda >= 1),
    CHECK (preco_venda > 0),
    CHECK (preco_custo >= 0),

    FOREIGN KEY (id_produto)
        REFERENCES produtos(id_produto)
        ON DELETE RESTRICT,

    FOREIGN KEY (id_produto, id_variacao)
        REFERENCES produto_variacoes(id_produto, id_variacao)
        ON DELETE RESTRICT
);

-- =====================================
-- TABELA DE CLIENTES
-- =====================================

CREATE TABLE IF NOT EXISTS clientes (
    id_cliente INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(150) NOT NULL,
    cpf VARCHAR(14) NOT NULL UNIQUE,
    email VARCHAR(254),
    telefone VARCHAR(20) NOT NULL,
    endereco VARCHAR(200),
    numero VARCHAR(20),
    complemento VARCHAR(100),
    bairro VARCHAR(100),
    cidade VARCHAR(100),
    estado VARCHAR(2),
    cep VARCHAR(9),
    obs TEXT,

    status_cliente ENUM(
        'Ativo',
        'Inativo'
    ) NOT NULL DEFAULT 'Ativo',

    tipo_cliente ENUM(
        'PessoaFisica',
        'PessoaJuridica'
    ) NOT NULL DEFAULT 'PessoaFisica'
);

-- =====================================
-- TABELA DE PEDIDOS
-- =====================================

CREATE TABLE IF NOT EXISTS pedidos (
    codigo INT AUTO_INCREMENT PRIMARY KEY,
    id_cliente INT NOT NULL,
    data_pedido DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    data_prevista_entrega DATE,

    status ENUM(
        'AguardandoPagamento',
        'EmAndamento',
        'Pago',
        'Cancelado'
    ) NOT NULL DEFAULT 'EmAndamento',

    forma_pagamento ENUM(
        'Pix',
        'Dinheiro',
        'CartaoCredito',
        'CartaoDebito',
        'Boleto'
    ),

    observacoes VARCHAR(500),
    desconto DECIMAL(12,2) NOT NULL DEFAULT 0,

    CHECK (desconto >= 0),

    FOREIGN KEY (id_cliente)
        REFERENCES clientes(id_cliente)
        ON DELETE RESTRICT
);

-- =====================================
-- TABELA DE ITENS DO PEDIDO
-- =====================================

CREATE TABLE IF NOT EXISTS itens_pedido (
    id_item INT AUTO_INCREMENT PRIMARY KEY,
    codigo_pedido INT NOT NULL,
    id_modalidade INT NOT NULL,
    quantidade INT NOT NULL,
    preco_unitario DECIMAL(12,2) NOT NULL,

    CHECK (quantidade > 0),
    CHECK (preco_unitario >= 0),

    FOREIGN KEY (codigo_pedido)
        REFERENCES pedidos(codigo)
        ON DELETE CASCADE,

    FOREIGN KEY (id_modalidade)
        REFERENCES produto_modalidades(id_modalidade)
        ON DELETE RESTRICT
);

-- =====================================
-- TABELA DE STATUS DAS COMPRAS
-- =====================================

CREATE TABLE IF NOT EXISTS compras_status (
    chave VARCHAR(201) PRIMARY KEY,

    status ENUM(
        'Aberto',
        'Solicitado',
        'Fechado',
        'Entregue'
    ) NOT NULL DEFAULT 'Aberto'
);

-- =====================================
-- TABELA DE USUÁRIOS
-- =====================================

CREATE TABLE IF NOT EXISTS usuarios (
    id_usuario INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(150) NOT NULL,
    email VARCHAR(254) NOT NULL UNIQUE,
    senha_hash VARCHAR(255) NOT NULL,
    ativo BOOLEAN NOT NULL DEFAULT TRUE
);

