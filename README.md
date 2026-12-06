# AutoTheme ☀️🌙

Programa leve para Windows (WinUI 3) que alterna automaticamente entre o tema claro e o escuro no horário que você escolher.

- Fica na área de notificação, sem janela aberta e sem consumo de CPU entre transições
- Horários configuráveis (duplo clique no ícone da área de notificação)
- Opção de iniciar com o Windows
- Reaplica o tema certo ao sair da suspensão ou ao mudar a hora do sistema

## Instalação
Baixe o `AutoTheme-Setup-1.0.exe` na página de [Releases](../../releases) e execute. Não precisa de privilégios de administrador.

## Compilar
```powershell
dotnet publish -c Release -p:Platform=x64 -o publish
```
O instalador é gerado com o [Inno Setup](https://jrsoftware.org/isinfo.php) a partir de `AutoTheme.iss`.
