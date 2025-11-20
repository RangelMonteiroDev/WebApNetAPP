# 📘 MeuSistemaImobiliario
Aplicação **ASP.NET Core 9** com **Razor Pages**, conectada ao **MySQL**, desenvolvida para gerenciar Imóveis, Pessoas e Usuários de forma simples e eficiente.  
Possui sistema de login, CRUDs completos e interface responsiva usando **Bootstrap**.

## 🚀 Tecnologias utilizadas
- ASP.NET Core 9 (Razor Pages)
- Entity Framework Core 9
- MySQL / MariaDB
- Bootstrap 5
- jQuery
- C# 13
- .NET CLI

## 📦 Estrutura do projeto
```
MeuSistemaImobiliario/
 ├── Data/
 ├── Migrations/
 ├── Models/
 ├── Pages/
 │     ├── Imovel/
 │     ├── Pessoas/
 │     ├── Usuarios/
 │     ├── Login/
 │     └── Shared/
 ├── wwwroot/
 └── appsettings.json
```

## 🛠 Pré-requisitos
- .NET 9 SDK  
- MySQL ou MariaDB  
- VS Code / Visual Studio / Rider (opcional)

## 🗄 Configuração do banco
Edite **appsettings.json**:
```json
"ConnectionStrings": {
  "DefaultConnection": "server=localhost;port=3306;user=root;password=SUA_SENHA;database=propertybd"
}
```

Criar banco:
```bash
dotnet ef database update
```

## ▶️ Como rodar
```bash
dotnet run
```
App em: https://localhost:5001

## 🔐 Login
Página: `/Login`  
Após login → acesso ao painel com CRUDs.

## 📍 Recursos
- CRUD de Imóveis, Pessoas e Usuários  
- Login com controle de acesso  
- Bootstrap 5  
- Validações jQuery  

## 🌐 Acesso externo (opcional)
Ngrok:
```bash
ngrok http 5001
```
Cloudflare Tunnel:
```bash
cloudflared tunnel --url http://localhost:5001
```

## 📄 Licença
Projeto para fins de estudo.

## 👤 Autor
**Rangel Monteiro**
