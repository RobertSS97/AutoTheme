# AutoTheme ☀️🌙

Programa leve para Windows (WinUI 3) que alterna automaticamente entre o tema claro e o escuro à hora que escolheres.

- Vive na bandeja do sistema, sem janela aberta e sem consumo de CPU entre transições
- Horários configuráveis (duplo clique no ícone da bandeja)
- Opção de iniciar com o Windows
- Reaplica o tema certo ao acordar do sono ou ao mudar a hora do sistema

## Instalação
Descarrega `AutoTheme-Setup-1.0.0.exe` na página de [Releases](../../releases) e executa. Não precisa de privilégios de administrador.

## Compilar
```powershell
dotnet publish -c Release -p:Platform=x64 -o publish
```
O instalador é gerado com o [Inno Setup](https://jrsoftware.org/isinfo.php) a partir de `AutoTheme.iss`.
