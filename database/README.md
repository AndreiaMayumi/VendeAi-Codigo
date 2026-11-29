# Banco de Dados - VendeAí

## 1. Visão geral

O VendeAí utiliza o MySQL como sistema gerenciador de banco de dados e a biblioteca MySqlConnector para realizar a comunicação entre a aplicação C# e o banco de dados.

## 2. Requisitos

- MySQL Server 8.0;
- MySQL Workbench (opcional, para administração);
- .NET SDK 10.0 para desenvolvimento;
- MySqlConnector, instalado como dependência do projeto.

## 3. Estrutura dos arquivos

| Arquivo | Finalidade |
|---|---|
| `01_criar_banco.sql` | Criação do banco de dados vendeai. |
| `02_criar_tabelas.sql` | Criação das tabelas e seus relacionamentos. |
| `03_configurar_usuario.sql` | Criação do usuário de acesso da aplicação e configuração das permissões. |
| `04_usuario_teste.sql` | Cadastro de um usuário para testes de desenvolvimento. |

## 4. Configuração do banco de dados local

Executar os scripts SQL na seguinte ordem:

1. `01_criar_banco.sql`
2. `02_criar_tabelas.sql`
3. `03_configurar_usuario.sql`
4. `04_usuario_teste.sql` (somente para testes)

Antes de executar o terceiro script, substituir o marcador de senha por uma senha segura, sem registrar a senha real no repositório.

## 5. Configuração da conexão

A comunicação com o banco de dados é realizada pela classe `ConexaoBanco.cs`.

Configurações atuais:

- Servidor: localhost
- Porta: 3306
- Banco de dados: vendeai
- Usuário: vendeai_app
- Senha: variável de ambiente VENDEAI_DB_PASSWORD

Para configurar a senha no PowerShell:

```powershell
$senha = Read-Host "Digite a senha do MySQL" -AsSecureString
$env:VENDEAI_DB_PASSWORD = [System.Net.NetworkCredential]::new("", $senha).Password
```

A configuração permanece disponível durante a sessão atual do terminal.

## 6. Execução da aplicação

A partir da pasta raiz do repositório:

```powershell
dotnet restore src/VendeAi/VendeAi.csproj
dotnet build src/VendeAi/VendeAi.csproj
dotnet run --project src/VendeAi/VendeAi.csproj
```

## 7. Estrutura do banco de dados

O banco possui as seguintes tabelas:

- produtos
- produto_variacoes
- produto_modalidades
- clientes
- pedidos
- itens_pedido
- compras_status
- usuarios

## 8. Segurança e integridade dos dados

A aplicação utiliza consultas parametrizadas, chaves estrangeiras e transações nas operações que envolvem múltiplos registros.

As senhas dos usuários da aplicação são armazenadas utilizando hash BCrypt.

As credenciais de conexão com o banco não devem ser incluídas no código-fonte ou publicadas no GitHub.

## 9. Implantação em nuvem

A configuração atual utiliza um servidor MySQL local.

Está prevista a implantação do banco de dados na AWS, permitindo o acesso centralizado aos dados pelos computadores autorizados.

As configurações de acesso ao ambiente em nuvem serão documentadas após a implantação.