# Neonite

Um programa só para deixar o Windows 11 do seu jeito: um relógio editável na área de trabalho, um player do Spotify na barra de tarefas, um mixer de volume por app e avisos de Caps Lock.

*[English below](#english)*

![Os quatro estilos prontos: Night City, Letreiro, Pôr do sol e Pixel](imagens/estilos.png)

## Relógio

Inspirado no Rainmeter. Você escolhe cada linha: o que aparece, a fonte, a cor, o tamanho e o lugar.

- **Linhas livres:** hora, segundos, data, dia da semana, clima, saudação, texto seu ou um traço. Adicione, esconda, duplique ou exclua.
- **Edição na própria área de trabalho:** arraste para mover. Use a roda do mouse ou o quadradinho no canto para mudar o tamanho. As linhas se alinham sozinhas; segure Alt para mover sem isso.
- **Aparência de cada linha:** fonte, grossura, cor, espaço entre letras, opacidade, brilho neon, sombra e efeito glitch.
- **Quatro estilos prontos**, para usar como estão ou como ponto de partida.
- **Discreto:** fica atrás das janelas, junto dos ícones.

![O editor do relógio](imagens/editor.png)

## Player e avisos

![A fila aberta acima do player, com músicas de exemplo](imagens/fila.png)

- **Player na barra:** capa, título, artista e botões. Com o Spotify fechado, mostra a última música, e o botão de tocar abre o Spotify minimizado.
- **Volume do Spotify:** gire a roda do mouse em cima do player.
- **Fila:** clique na música para ver as próximas. Clique em uma delas para tocar.
- **A seguir:** um cartão mostra a próxima música pouco antes de a atual acabar.
- **Mixer de volume:** o botão de som da barra abre o volume de cada app. A roda do mouse em cima dele muda o volume geral.
- **Teclas de bloqueio:** um aviso aparece ao ligar ou desligar Caps, Num ou Scroll Lock.

O relógio, o player e cada aviso podem ser desligados no menu do botão direito do relógio ou do player.

O programa está em 10 idiomas: português, inglês, espanhol, francês, alemão, italiano, russo, japonês, coreano e chinês simplificado. Ele segue o idioma do Windows, e dá para trocar no mesmo menu.

## Requisitos

- Windows 11, 64 bits
- Para o player, o Spotify para computador. A fila e o cartão "A seguir" precisam da versão da **Microsoft Store**.

## Como compilar

O projeto usa o compilador C# que já vem no Windows. Só precisa do [SDK do Windows](https://developer.microsoft.com/windows/downloads/windows-sdk/) instalado. Baixe o código, abra o PowerShell na pasta e rode:

```powershell
powershell -ExecutionPolicy Bypass -File .\compilar.ps1
```

Isso gera o `Neonite.exe`. Ele precisa da pasta `fontes` ao lado.

## Como usar

1. Abra o `Neonite.exe`. Na primeira vez, o editor do relógio abre junto.
2. Escreva sua cidade em **Cidade do clima** e clique em **Trocar**.
3. Arraste e ajuste as linhas. Tudo muda e fica salvo na hora.

Depois, dê dois cliques em uma linha para voltar ao editor. O botão direito mostra o menu, com "Travado no lugar" e "Iniciar com o Windows". Se tudo estiver escondido, abra o `Neonite.exe` de novo: o editor aparece.

Para esconder um programa do mixer, crie o arquivo `ocultos-no-mixer.txt` ao lado do Neonite, com o nome de um `.exe` por linha, e abra o Neonite de novo.

### Montar o próprio texto do relógio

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

O relógio acessa o [Open-Meteo](https://open-meteo.com), para procurar a cidade que você digita e buscar a previsão pelas coordenadas dela. Sem cidade, ele não faz isso. A fila do player busca as músicas pelo `spotify_cli.exe`, que vem com o Spotify, e baixa as capas delas. As configurações e a última música ficam em arquivos ao lado do programa.

## Limitações

- Testado em um só computador, com Windows 11 em português e uma tela 1920x1080 sem ampliação.
- As traduções ainda não foram revisadas por falantes nativos. Correções são bem-vindas em [`Lang.cs`](Lang.cs).
- Uma atualização do Windows pode mudar a barra de tarefas e quebrar o encaixe do player.
- Em outros idiomas do Windows, o botão de som pode não ser reconhecido. Nesse caso ele abre o painel normal do Windows.

Se algo falhar, o registro de erros fica em `erros.log`, ao lado do programa.

## English

One app for Windows 11 with a fully editable desktop clock (inspired by Rainmeter), a small Spotify player in the taskbar with the playback queue, a per-app volume mixer and Caps Lock notices. Each part can be turned off in the right-click menu.

- **Build** with `powershell -ExecutionPolicy Bypass -File .\compilar.ps1`. You need the Windows SDK installed. Keep the `fontes` folder next to `Neonite.exe`.
- **Spotify volume:** scroll the mouse wheel over the player.
- **Edit the clock** by double-clicking a line. Right-click the clock or the player for the menu.
- **Requires** 64-bit Windows 11. The player needs the Spotify desktop app; the queue needs its **Microsoft Store** version.
- **Antivirus:** the app isn't code-signed, and Microsoft Defender has flagged it as `Behavior:Win32/Persistence.A!ml` because it can register itself to start with Windows. It only does so if you turn that option on.
- **Network:** Open-Meteo for the city search and the forecast, and Spotify for the queue and its covers.
- **Interface** available in 10 languages. It follows your Windows language; change it in the right-click menu. The codes used in clock lines, such as `{temp}` (temperature) and `{cidade}` (city), are the same in every language.

## Créditos e licença

- Código: [MIT](LICENSE).
- Previsão do tempo: [Open-Meteo](https://open-meteo.com), sob [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/).
- Fontes: licença SIL Open Font License 1.1. Os textos estão em [`fontes/licencas`](fontes/licencas).

Projeto independente, sem vínculo com o Spotify, o Rainmeter ou a Microsoft. Spotify é marca registrada da Spotify AB.
