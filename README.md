Como Usar
Interface Gráfica (Windows Forms)
Configure o scan:

Defina a rede no formato CIDR (ex: 192.168.1.0/24)

Ajuste o timeout conforme necessário

Configure o número de threads para balancear performance

Inicie o scan:

Clique no botão "INICIAR SCAN"

Acompanhe o progresso pela barra de status

Analise os resultados:

Visualize hosts ativos e portas abertas

Veja detalhes dos serviços encontrados

Exporte relatórios:

Após o scan, escolha salvar o relatório

Formatos disponíveis: CSV, JSON

## ✨ Funcionalidades

- 🔍 **Descoberta de Hosts**: Ping sweep para identificar hosts ativos na rede
- 📡 **Scan de Portas**: Verifica portas comuns (22, 80, 443, 3306, 3389, etc.)
- 🧵 **Multithreading**: Scan paralelo para alta performance
- 🏷️ **Detecção de Serviços**: Identifica serviços rodando nas portas abertas
- 📝 **Captura de Banner**: Coleta banners para identificar versões de serviços
- 📊 **Múltiplos Formatos de Relatório**:
  - CSV (para análise em Excel)
  - JSON (para integração com outras ferramentas)
- 🎨 **Interface Amigável**: Windows Forms com design moderno
- ⚡ **Alta Performance**: Otimizado com Task Parallel Library (TPL)

---

## 🛠️ Tecnologias Utilizadas

| Tecnologia | Descrição |
|------------|-----------|
| **C# 12** | Linguagem principal |
| **.NET 8.0** | Framework base |
| **Windows Forms** | Interface gráfica |
| **System.Net** | Comunicação em rede |
| **Newtonsoft.Json** | Exportação para JSON |
| **TPL** | Programação paralela |

---

## 📋 Portas Escaneadas

| Porta | Serviço | Porta | Serviço |
|-------|---------|-------|---------|
| 21 | FTP | 443 | HTTPS |
| 22 | SSH | 445 | SMB |
| 23 | Telnet | 993 | IMAPS |
| 25 | SMTP | 995 | POP3S |
| 53 | DNS | 3306 | MySQL |
| 80 | HTTP | 3389 | RDP |
| 110 | POP3 | 5432 | PostgreSQL |
| 111 | RPC | 5900 | VNC |
| 135 | MSRPC | 6379 | Redis |
| 139 | NetBIOS | 8080 | HTTP-Alt |
| 143 | IMAP | 8443 | HTTPS-Alt |

---

## 🚦 Como Executar

### Pré-requisitos
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download) ou superior
- Windows 10/11 (para interface gráfica)

## Clone o repositório
cd NetworkScanner
dotnet run 
