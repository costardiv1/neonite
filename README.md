# Neonite

Um relógio para a área de trabalho do Windows 11 em que você escolhe cada linha: o que aparece, a fonte, a cor, o tamanho e o lugar. Inspirado no Rainmeter.

*[English below](#english)*

![Os quatro estilos prontos: Night City, Letreiro, Pôr do sol e Pixel](imagens/estilos.png)

## O que faz

- **Linhas livres:** hora, segundos, data, dia da semana, clima, saudação, texto seu ou um traço. Adicione, esconda, duplique ou exclua.
- **Edição na própria área de trabalho:** arraste para mover. Use a roda do mouse ou o quadradinho no canto para mudar o tamanho. As linhas se alinham sozinhas; segure Alt para mover sem isso.
- **Aparência de cada linha:** fonte, grossura, cor, espaço entre letras, opacidade, brilho neon, sombra e efeito glitch.
- **Quatro estilos prontos**, para usar como estão ou como ponto de partida.
- **Discreto:** fica atrás das janelas, junto dos ícones.

![O editor do Neonite](imagens/editor.png)

## Como compilar

Não precisa instalar nada: o projeto usa o compilador C# que já vem no Windows. Baixe o código, abra o PowerShell na pasta e rode:

```powershell
powershell -ExecutionPolicy Bypass -File .\compilar.ps1
```

Isso gera o `Neonite.exe`. Ele precisa da pasta `fontes` ao lado.

## Como usar

1. Abra o `Neonite.exe`. Na primeira vez, o editor abre junto.
2. Escreva sua cidade em **Cidade do clima** e clique em **Trocar**.
3. Arraste e ajuste as linhas. Tudo muda e fica salvo na hora.

Depois, dê dois cliques em uma linha para voltar ao editor. O botão direito mostra o menu, com "Travado no lugar" e "Iniciar com o Windows".

### Montar o próprio texto

O que fica entre chaves é trocado pelo valor do momento. Exemplo: `Hoje faz {temp} em {cidade}`.

| Código | Mostra |
| --- | --- |
| `{HH:mm}`, `{HH:mm:ss}` | Hora |
| `{dddd}`, `{d 'de' MMMM, yyyy}` | Dia da semana, data |
| `{temp}`, `{sensacao}`, `{max}`, `{min}` | Temperaturas |
| `{clima}`, `{chuva}` | Como está o tempo, chance de chuva no dia |
| `{cidade}`, `{saudacao}` | Cidade, "Bom dia" e afins |

Hora e data aceitam os [formatos do .NET](https://learn.microsoft.com/dotnet/standard/base-types/custom-date-and-time-format-strings). Para usar outras fontes, coloque os arquivos `.ttf` ou `.otf` na pasta `fontes` e abra o Neonite de novo.

## Aviso do antivírus

O programa não tem assinatura digital. Durante o desenvolvimento, o Microsoft Defender chegou a colocá-lo em quarentena com o alerta `Behavior:Win32/Persistence.A!ml`, que trata de programas que se registram para abrir com o Windows. O Neonite só faz isso se você marcar "Iniciar com o Windows". O código está todo aqui para você conferir antes de compilar.

## Internet e privacidade

O Neonite só acessa o [Open-Meteo](https://open-meteo.com), para procurar a cidade que você digita e buscar a previsão pelas coordenadas dela. Sem cidade, ele não acessa a internet. As configurações ficam em `neonite.json`, ao lado do programa.

## Limitações

- Testado em um só computador, com Windows 11 em português e uma tela 1920x1080 sem ampliação.
- A interface está só em português.

## English

A desktop clock for Windows 11, inspired by Rainmeter. Every line is editable: choose what it shows, its font, color, size and glow, and drag it anywhere on the desktop.

- **Build** with `powershell -ExecutionPolicy Bypass -File .\compilar.ps1`. It uses the C# compiler included with Windows. Keep the `fontes` folder next to `Neonite.exe`.
- **Edit** by double-clicking a line. Right-click for the menu.
- **Antivirus:** the app isn't code-signed, and Microsoft Defender has flagged it as `Behavior:Win32/Persistence.A!ml` because it can register itself to start with Windows. It only does so if you turn that option on.
- **Network:** it only contacts Open-Meteo, for the city search and the forecast.
- **Interface** is in Portuguese only, for now.

## Créditos e licença

- Código: [MIT](LICENSE).
- Previsão do tempo: [Open-Meteo](https://open-meteo.com), sob [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
- Fontes: licença SIL Open Font License 1.1. Os textos estão em [`fontes/licencas`](fontes/licencas).

Projeto independente, sem vínculo com o Rainmeter nem com a Microsoft.
