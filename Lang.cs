// Textos da interface. A chave é o texto em português; as colunas seguem a ordem de All.
using System;
using System.Collections.Generic;
using System.Globalization;

static class Lang
{
    public static readonly string[][] All =
    {
        new[] { "pt", "Português" }, new[] { "en", "English" }, new[] { "es", "Español" }, new[] { "fr", "Français" },
        new[] { "de", "Deutsch" }, new[] { "it", "Italiano" }, new[] { "ru", "Русский" }, new[] { "ja", "日本語" },
        new[] { "ko", "한국어" }, new[] { "zh", "简体中文" }
    };

    static readonly string[] Cultures = { "pt-BR", "en-US", "es-ES", "fr-FR", "de-DE", "it-IT", "ru-RU", "ja-JP", "ko-KR", "zh-CN" };
    static readonly string[] Dates = { DatePt, "MMMM d, yyyy", "d 'de' MMMM 'de' yyyy", "d MMMM yyyy", "d. MMMM yyyy", "d MMMM yyyy", "d MMMM yyyy", "yyyy年M月d日", "yyyy년 M월 d일", "yyyy年M月d日" };
    static readonly string[] Days = { DayPt, "MMMM d", "d 'de' MMMM", "d MMMM", "d. MMMM", "d MMMM", "d MMMM", "M月d日", "M월 d일", "M月d日" };
    public const string DatePt = "d 'de' MMMM, yyyy", DayPt = "d 'de' MMMM";

    static int current;
    static CultureInfo culture = new CultureInfo(Cultures[0], false);
    public static CultureInfo Culture { get { return culture; } }
    public static string Code { get { return All[current][0]; } }
    public static string Date { get { return Dates[current]; } }
    public static string Day { get { return Days[current]; } }
    public static string Numeric { get { return current == 1 ? "MM/dd/yyyy" : current >= 7 ? "yyyy/MM/dd" : "dd/MM/yyyy"; } }
    public static bool English { get { return current == 1; } }

    // Nulo: segue o idioma do Windows; se não houver tradução, inglês.
    public static void Set(string code)
    {
        if (code == null) code = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        int i = Array.FindIndex(All, x => x[0] == code);
        current = i < 0 ? 1 : i;
        culture = new CultureInfo(Cultures[current], false);
    }

    public static string T(string pt)
    {
        string[] row;
        return current == 0 || !Table.TryGetValue(pt, out row) ? pt : row[current - 1];
    }

    // en, es, fr, de, it, ru, ja, ko, zh
    static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>
    {
        // Player
        { "Anterior", new[] { "Previous", "Anterior", "Précédent", "Zurück", "Precedente", "Назад", "前へ", "이전", "上一首" } },
        { "Próxima", new[] { "Next", "Siguiente", "Suivant", "Weiter", "Successivo", "Далее", "次へ", "다음", "下一首" } },
        { "Tocar", new[] { "Play", "Reproducir", "Lecture", "Wiedergeben", "Riproduci", "Воспроизвести", "再生", "재생", "播放" } },
        { "Pausar", new[] { "Pause", "Pausar", "Pause", "Pausieren", "Pausa", "Пауза", "一時停止", "일시정지", "暂停" } },
        { "Tocar ou pausar", new[] { "Play or pause", "Reproducir o pausar", "Lecture ou pause", "Wiedergeben oder pausieren", "Riproduci o metti in pausa", "Воспроизведение или пауза", "再生または一時停止", "재생 또는 일시정지", "播放或暂停" } },
        { "Abrindo o Spotify...", new[] { "Opening Spotify...", "Abriendo Spotify...", "Ouverture de Spotify...", "Spotify wird geöffnet...", "Apertura di Spotify...", "Открываю Spotify...", "Spotify を開いています...", "Spotify 여는 중...", "正在打开 Spotify..." } },
        { "Abrir o Spotify e tocar", new[] { "Open Spotify and play", "Abrir Spotify y reproducir", "Ouvrir Spotify et lancer la lecture", "Spotify öffnen und wiedergeben", "Apri Spotify e riproduci", "Открыть Spotify и включить", "Spotify を開いて再生", "Spotify를 열고 재생", "打开 Spotify 并播放" } },

        // Menu do player
        { "Abrir Spotify", new[] { "Open Spotify", "Abrir Spotify", "Ouvrir Spotify", "Spotify öffnen", "Apri Spotify", "Открыть Spotify", "Spotify を開く", "Spotify 열기", "打开 Spotify" } },
        { "Abrir a fila ao clicar na música", new[] { "Open the queue when clicking the song", "Abrir la cola al hacer clic en la canción", "Ouvrir la file d'attente en cliquant sur le titre", "Warteschlange beim Klick auf den Song öffnen", "Apri la coda facendo clic sul brano", "Открывать очередь по щелчку на песне", "曲をクリックしたらキューを開く", "노래를 클릭하면 재생목록 열기", "点击歌曲时打开播放队列" } },
        { "Mostrar a próxima música", new[] { "Show the next song", "Mostrar la siguiente canción", "Afficher le titre suivant", "Nächsten Song anzeigen", "Mostra il brano successivo", "Показывать следующую песню", "次の曲を表示", "다음 노래 표시", "显示下一首歌曲" } },
        { "Avisar Caps, Num e Scroll Lock", new[] { "Show Caps, Num and Scroll Lock changes", "Avisar de Caps, Num y Scroll Lock", "Signaler Caps, Num et Scroll Lock", "Caps, Num und Scroll Lock anzeigen", "Avvisa per Caps, Num e Scroll Lock", "Сообщать о Caps, Num и Scroll Lock", "Caps、Num、Scroll Lock を通知", "Caps, Num, Scroll Lock 알림", "提示 Caps、Num 和 Scroll Lock" } },
        { "Abrir o mixer no botão de som", new[] { "Open the mixer from the sound button", "Abrir el mezclador con el botón de sonido", "Ouvrir le mélangeur avec le bouton du son", "Mixer über das Lautstärkesymbol öffnen", "Apri il mixer dal pulsante audio", "Открывать микшер кнопкой звука", "音量ボタンでミキサーを開く", "소리 버튼으로 믹서 열기", "点击声音按钮打开合成器" } },
        { "Idioma", new[] { "Language", "Idioma", "Langue", "Sprache", "Lingua", "Язык", "言語", "언어", "语言" } },
        { "Automático (Windows)", new[] { "Automatic (Windows)", "Automático (Windows)", "Automatique (Windows)", "Automatisch (Windows)", "Automatico (Windows)", "Автоматически (Windows)", "自動 (Windows)", "자동 (Windows)", "自动 (Windows)" } },
        { "Iniciar com o Windows", new[] { "Start with Windows", "Iniciar con Windows", "Démarrer avec Windows", "Mit Windows starten", "Avvia con Windows", "Запускать вместе с Windows", "Windows の起動時に開始", "Windows 시작 시 실행", "随 Windows 启动" } },
        { "Mostrar o player", new[] { "Show the player", "Mostrar el reproductor", "Afficher le lecteur", "Player anzeigen", "Mostra il player", "Показывать плеер", "プレーヤーを表示", "플레이어 표시", "显示播放器" } },
        { "Mostrar o relógio", new[] { "Show the clock", "Mostrar el reloj", "Afficher l'horloge", "Uhr anzeigen", "Mostra l'orologio", "Показывать часы", "時計を表示", "시계 표시", "显示时钟" } },
        { "Editar relógio…", new[] { "Edit clock…", "Editar reloj…", "Modifier l'horloge…", "Uhr bearbeiten…", "Modifica orologio…", "Изменить часы…", "時計を編集…", "시계 편집…", "编辑时钟…" } },
        { "Fechar Neonite", new[] { "Close Neonite", "Cerrar Neonite", "Fermer Neonite", "Neonite schließen", "Chiudi Neonite", "Закрыть Neonite", "Neonite を閉じる", "Neonite 닫기", "关闭 Neonite" } },

        // Fila e próxima música
        { "A seguir", new[] { "Up next", "A continuación", "À suivre", "Als Nächstes", "Prossimo", "Далее", "次に再生", "다음 곡", "接下来播放" } },
        { "Tocando agora", new[] { "Now playing", "Reproduciendo", "En cours de lecture", "Läuft gerade", "In riproduzione", "Сейчас играет", "再生中", "재생 중", "正在播放" } },
        { "A fila está vazia", new[] { "The queue is empty", "La cola está vacía", "La file d'attente est vide", "Die Warteschlange ist leer", "La coda è vuota", "Очередь пуста", "キューは空です", "재생목록이 비어 있습니다", "播放队列为空" } },

        // Teclas
        { "{0} ativado", new[] { "{0} on", "{0} activado", "{0} activé", "{0} ein", "{0} attivato", "{0} включён", "{0} オン", "{0} 켜짐", "{0} 已开启" } },
        { "{0} desativado", new[] { "{0} off", "{0} desactivado", "{0} désactivé", "{0} aus", "{0} disattivato", "{0} выключен", "{0} オフ", "{0} 꺼짐", "{0} 已关闭" } },

        // Mixer
        { "Mixer de volume", new[] { "Volume mixer", "Mezclador de volumen", "Mélangeur de volume", "Lautstärkemixer", "Mixer volume", "Микшер громкости", "音量ミキサー", "볼륨 믹서", "音量合成器" } },
        { "Volume de {0}", new[] { "{0} volume", "Volumen de {0}", "Volume de {0}", "Lautstärke von {0}", "Volume di {0}", "Громкость: {0}", "{0} の音量", "{0} 볼륨", "{0} 的音量" } },
        { "mudo", new[] { "muted", "silencio", "muet", "stumm", "muto", "без звука", "ミュート", "음소거", "静音" } },
        { "Silenciar", new[] { "Mute", "Silenciar", "Couper le son", "Stummschalten", "Disattiva audio", "Отключить звук", "ミュート", "음소거", "静音" } },
        { "Ativar som", new[] { "Unmute", "Activar sonido", "Rétablir le son", "Stummschaltung aufheben", "Riattiva audio", "Включить звук", "ミュート解除", "음소거 해제", "取消静音" } },
        { "Sons do sistema", new[] { "System sounds", "Sonidos del sistema", "Sons système", "Systemsounds", "Suoni di sistema", "Системные звуки", "システム音", "시스템 소리", "系统声音" } },
        { "Mais configurações de som", new[] { "More sound settings", "Más opciones de sonido", "Plus de paramètres de son", "Weitere Soundeinstellungen", "Altre impostazioni audio", "Другие параметры звука", "その他のサウンド設定", "추가 소리 설정", "更多声音设置" } },
        { "Nenhuma saída de som encontrada", new[] { "No sound output found", "No se encontró ninguna salida de sonido", "Aucune sortie audio trouvée", "Keine Audioausgabe gefunden", "Nessuna uscita audio trovata", "Устройство вывода звука не найдено", "サウンド出力が見つかりません", "소리 출력 장치 없음", "未找到声音输出设备" } },
        { "Sem saída de som", new[] { "No sound output", "Sin salida de sonido", "Aucune sortie audio", "Keine Audioausgabe", "Nessuna uscita audio", "Нет вывода звука", "サウンド出力なし", "소리 출력 없음", "无声音输出" } },
        { "Nenhum app usando o som", new[] { "No apps are using sound", "Ninguna app está usando el sonido", "Aucune application n'utilise le son", "Keine App verwendet Audio", "Nessuna app sta usando l'audio", "Ни одно приложение не использует звук", "サウンドを使用中のアプリはありません", "소리를 사용하는 앱 없음", "没有应用正在使用声音" } },

        // Menu do botão de som
        { "Configurações rápidas", new[] { "Quick settings", "Configuración rápida", "Paramètres rapides", "Schnelleinstellungen", "Impostazioni rapide", "Быстрые параметры", "クイック設定", "빠른 설정", "快速设置" } },
        { "Mixer do Windows", new[] { "Windows mixer", "Mezclador de Windows", "Mélangeur Windows", "Windows-Mixer", "Mixer di Windows", "Микшер Windows", "Windows のミキサー", "Windows 믹서", "Windows 合成器" } },
        { "Configurações de som", new[] { "Sound settings", "Configuración de sonido", "Paramètres de son", "Soundeinstellungen", "Impostazioni audio", "Параметры звука", "サウンドの設定", "소리 설정", "声音设置" } },

        // Menu do relógio
        { "Esconder esta linha", new[] { "Hide this line", "Ocultar esta línea", "Masquer cette ligne", "Diese Zeile ausblenden", "Nascondi questa riga", "Скрыть эту строку", "この行を隠す", "이 줄 숨기기", "隐藏此行" } },
        { "Travado no lugar", new[] { "Locked in place", "Bloqueado en su sitio", "Position verrouillée", "Position gesperrt", "Posizione bloccata", "Закрепить на месте", "位置を固定", "위치 고정", "锁定位置" } },
        { "Mover tudo junto", new[] { "Move everything together", "Mover todo junto", "Tout déplacer ensemble", "Alles zusammen bewegen", "Sposta tutto insieme", "Перемещать всё вместе", "まとめて移動", "모두 함께 이동", "一起移动" } },
        { "Estilo pronto", new[] { "Ready-made style", "Estilo listo", "Style prédéfini", "Fertiger Stil", "Stile pronto", "Готовый стиль", "スタイル", "기본 스타일", "预设样式" } },
        { "Estilo pronto…", new[] { "Styles…", "Estilos…", "Styles…", "Stile…", "Stili…", "Стили…", "スタイル…", "스타일…", "样式…" } },
        { "Desfazer", new[] { "Undo", "Deshacer", "Annuler", "Rückgängig", "Annulla", "Отменить", "元に戻す", "실행 취소", "撤销" } },
        { "Player e avisos", new[] { "Player and notices", "Reproductor y avisos", "Lecteur et notifications", "Player und Hinweise", "Player e avvisi", "Плеер и уведомления", "プレーヤーと通知", "플레이어 및 알림", "播放器和提示" } },
        { "Night City", new[] { "Night City", "Night City", "Night City", "Night City", "Night City", "Night City", "Night City", "Night City", "Night City" } },
        { "Letreiro", new[] { "Signboard", "Letrero", "Enseigne", "Leuchtschild", "Insegna", "Вывеска", "看板", "간판", "招牌" } },
        { "Pôr do sol", new[] { "Sunset", "Atardecer", "Coucher de soleil", "Sonnenuntergang", "Tramonto", "Закат", "夕焼け", "노을", "日落" } },
        { "Pixel (o antigo)", new[] { "Pixel", "Píxel", "Pixel", "Pixel", "Pixel", "Пиксели", "ピクセル", "픽셀", "像素" } },

        // Editor do relógio
        { "Linhas", new[] { "Lines", "Líneas", "Lignes", "Zeilen", "Righe", "Строки", "行", "줄", "行" } },
        { "Adicionar linha", new[] { "Add line", "Añadir línea", "Ajouter une ligne", "Zeile hinzufügen", "Aggiungi riga", "Добавить строку", "行を追加", "줄 추가", "添加行" } },
        { "Diminuir tudo", new[] { "Shrink all", "Reducir todo", "Tout réduire", "Verkleinern", "Riduci tutto", "Уменьшить всё", "すべて縮小", "모두 축소", "全部缩小" } },
        { "Aumentar tudo", new[] { "Enlarge all", "Ampliar todo", "Tout agrandir", "Vergrößern", "Ingrandisci", "Увеличить всё", "すべて拡大", "모두 확대", "全部放大" } },
        { "Cidade do clima", new[] { "Weather city", "Ciudad del tiempo", "Ville pour la météo", "Stadt für das Wetter", "Città del meteo", "Город для погоды", "天気の都市", "날씨 도시", "天气城市" } },
        { "Trocar", new[] { "Change", "Cambiar", "Changer", "Ändern", "Cambia", "Сменить", "変更", "변경", "更改" } },
        { "Procurando…", new[] { "Searching…", "Buscando…", "Recherche…", "Suche…", "Ricerca…", "Поиск…", "検索中…", "검색 중…", "正在搜索…" } },
        { "Não achei essa cidade. Confira o nome.", new[] { "City not found. Check the name.", "No encontré esa ciudad. Revisa el nombre.", "Ville introuvable. Vérifiez le nom.", "Stadt nicht gefunden. Prüfe den Namen.", "Città non trovata. Controlla il nome.", "Город не найден. Проверьте название.", "都市が見つかりません。名前を確認してください。", "도시를 찾을 수 없습니다. 이름을 확인하세요.", "找不到该城市。请检查名称。" } },
        { "Clima de {0}.", new[] { "Weather for {0}.", "Tiempo de {0}.", "Météo de {0}.", "Wetter für {0}.", "Meteo di {0}.", "Погода: {0}.", "{0} の天気。", "{0} 날씨.", "{0} 的天气。" } },
        { "Não consegui procurar. Veja se a internet está funcionando.", new[] { "Search failed. Check your internet connection.", "No se pudo buscar. Revisa tu conexión a internet.", "Échec de la recherche. Vérifiez votre connexion Internet.", "Suche fehlgeschlagen. Prüfe die Internetverbindung.", "Ricerca non riuscita. Controlla la connessione a Internet.", "Не удалось выполнить поиск. Проверьте подключение к интернету.", "検索できませんでした。インターネット接続を確認してください。", "검색하지 못했습니다. 인터넷 연결을 확인하세요.", "搜索失败。请检查网络连接。" } },
        { "Texto livre", new[] { "Free text", "Texto libre", "Texte libre", "Freier Text", "Testo libero", "Свой текст", "自由テキスト", "자유 텍스트", "自定义文本" } },
        { "Seu texto", new[] { "Your text", "Tu texto", "Votre texte", "Dein Text", "Il tuo testo", "Ваш текст", "テキスト", "텍스트", "你的文本" } },
        { "Ícone do clima", new[] { "Weather icon", "Icono del tiempo", "Icône météo", "Wettersymbol", "Icona del meteo", "Значок погоды", "天気アイコン", "날씨 아이콘", "天气图标" } },
        { "Traço", new[] { "Bar", "Trazo", "Trait", "Strich", "Linea", "Черта", "線", "선", "线条" } },
        { "(vazio)", new[] { "(empty)", "(vacío)", "(vide)", "(leer)", "(vuoto)", "(пусто)", "(空)", "(비어 있음)", "(空)" } },
        { "Mostrar ou esconder", new[] { "Show or hide", "Mostrar u ocultar", "Afficher ou masquer", "Ein- oder ausblenden", "Mostra o nascondi", "Показать или скрыть", "表示/非表示", "표시 또는 숨기기", "显示或隐藏" } },
        { "Nenhuma linha ainda. Clique em \"Adicionar linha\" ou escolha um estilo pronto.", new[] { "No lines yet. Click \"Add line\" or pick a style.", "Aún no hay líneas. Haz clic en \"Añadir línea\" o elige un estilo.", "Aucune ligne pour l'instant. Cliquez sur « Ajouter une ligne » ou choisissez un style.", "Noch keine Zeilen. Klicke auf „Zeile hinzufügen“ oder wähle einen Stil.", "Ancora nessuna riga. Fai clic su \"Aggiungi riga\" o scegli uno stile.", "Строк пока нет. Нажмите «Добавить строку» или выберите стиль.", "まだ行がありません。「行を追加」をクリックするか、スタイルを選んでください。", "아직 줄이 없습니다. \"줄 추가\"를 클릭하거나 스타일을 선택하세요.", "还没有任何行。点击“添加行”或选择一个样式。" } },
        { "Arraste as linhas direto na área de trabalho. O quadradinho no canto e a rodinha do mouse mudam o tamanho.", new[] { "Drag the lines directly on the desktop. The small square in the corner and the mouse wheel change the size.", "Arrastra las líneas directamente en el escritorio. El cuadradito de la esquina y la rueda del ratón cambian el tamaño.", "Faites glisser les lignes directement sur le bureau. Le petit carré dans le coin et la molette changent la taille.", "Ziehe die Zeilen direkt auf dem Desktop. Das kleine Quadrat in der Ecke und das Mausrad ändern die Größe.", "Trascina le righe direttamente sul desktop. Il quadratino nell'angolo e la rotellina del mouse cambiano la dimensione.", "Перетаскивайте строки прямо на рабочем столе. Квадратик в углу и колёсико мыши меняют размер.", "デスクトップ上で行を直接ドラッグできます。角の小さな四角とマウスホイールでサイズが変わります。", "바탕 화면에서 줄을 직접 끌어 옮기세요. 모서리의 작은 사각형과 마우스 휠로 크기를 바꿉니다.", "直接在桌面上拖动各行。角上的小方块和鼠标滚轮可调整大小。" } },
        { "Comprimento", new[] { "Length", "Longitud", "Longueur", "Länge", "Lunghezza", "Длина", "長さ", "길이", "长度" } },
        { "Espessura", new[] { "Thickness", "Grosor", "Épaisseur", "Dicke", "Spessore", "Толщина", "太さ", "두께", "粗细" } },
        { "Tamanho", new[] { "Size", "Tamaño", "Taille", "Größe", "Dimensione", "Размер", "サイズ", "크기", "大小" } },
        { "Espaço entre as letras", new[] { "Letter spacing", "Espacio entre letras", "Espacement des lettres", "Buchstabenabstand", "Spazio tra le lettere", "Интервал между буквами", "文字間隔", "글자 간격", "字间距" } },
        { "Esticar até a largura (0 = não esticar)", new[] { "Stretch to width (0 = off)", "Estirar hasta el ancho (0 = no estirar)", "Étirer à la largeur (0 = non)", "Auf Breite strecken (0 = aus)", "Allarga fino a (0 = no)", "Растянуть до ширины (0 = нет)", "幅に合わせて広げる (0 = オフ)", "너비에 맞춰 늘리기 (0 = 끔)", "拉伸到宽度（0 = 不拉伸）" } },
        { "Opacidade", new[] { "Opacity", "Opacidad", "Opacité", "Deckkraft", "Opacità", "Непрозрачность", "不透明度", "불투명도", "不透明度" } },
        { "Brilho neon", new[] { "Neon glow", "Brillo neón", "Lueur néon", "Neonleuchten", "Bagliore neon", "Неоновое свечение", "ネオンの光", "네온 빛", "霓虹光晕" } },
        { "Sombra", new[] { "Shadow", "Sombra", "Ombre", "Schatten", "Ombra", "Тень", "影", "그림자", "阴影" } },
        { "Efeito glitch", new[] { "Glitch effect", "Efecto glitch", "Effet glitch", "Glitch-Effekt", "Effetto glitch", "Эффект глитча", "グリッチ効果", "글리치 효과", "故障效果" } },
        { "Alinhamento", new[] { "Alignment", "Alineación", "Alignement", "Ausrichtung", "Allineamento", "Выравнивание", "配置", "정렬", "对齐" } },
        { "Esquerda", new[] { "Left", "Izquierda", "Gauche", "Links", "Sinistra", "По левому краю", "左", "왼쪽", "左" } },
        { "Centro", new[] { "Center", "Centro", "Centre", "Mitte", "Centro", "По центру", "中央", "가운데", "居中" } },
        { "Direita", new[] { "Right", "Derecha", "Droite", "Rechts", "Destra", "По правому краю", "右", "오른쪽", "右" } },
        { "Posição na tela", new[] { "Position on screen", "Posición en pantalla", "Position à l'écran", "Position auf dem Bildschirm", "Posizione sullo schermo", "Положение на экране", "画面上の位置", "화면 위치", "屏幕位置" } },
        { "Duplicar linha", new[] { "Duplicate line", "Duplicar línea", "Dupliquer la ligne", "Zeile duplizieren", "Duplica riga", "Дублировать строку", "行を複製", "줄 복제", "复制行" } },
        { "Excluir linha", new[] { "Delete line", "Eliminar línea", "Supprimer la ligne", "Zeile löschen", "Elimina riga", "Удалить строку", "行を削除", "줄 삭제", "删除行" } },
        { "O que mostrar", new[] { "What to show", "Qué mostrar", "Contenu à afficher", "Was angezeigt wird", "Cosa mostrare", "Что показывать", "表示する内容", "표시할 내용", "显示内容" } },
        { "Texto", new[] { "Text", "Texto", "Texte", "Text", "Testo", "Текст", "テキスト", "텍스트", "文本" } },
        { "Dá para misturar. Exemplo: Hoje faz {temp} em {cidade}. O que fica entre chaves é trocado sozinho.", new[] { "You can mix them. Example: It's {temp} in {cidade} today. Anything in braces is replaced automatically.", "Puedes combinar. Ejemplo: Hoy hace {temp} en {cidade}. Lo que está entre llaves se reemplaza solo.", "Vous pouvez combiner. Exemple : Il fait {temp} à {cidade}. Ce qui est entre accolades est remplacé automatiquement.", "Alles lässt sich mischen. Beispiel: Heute {temp} in {cidade}. Was in Klammern steht, wird automatisch ersetzt.", "Puoi combinare. Esempio: Oggi ci sono {temp} a {cidade}. Ciò che è tra parentesi graffe viene sostituito da solo.", "Можно сочетать. Пример: Сегодня {temp}, {cidade}. Всё в фигурных скобках подставляется автоматически.", "組み合わせもできます。例: 今日の{cidade}は{temp}。波かっこの中は自動で置き換わります。", "섞어 쓸 수 있습니다. 예: 오늘 {cidade} {temp}. 중괄호 안의 내용은 자동으로 바뀝니다.", "可以混合使用。例如：今天{cidade} {temp}。花括号中的内容会自动替换。" } },
        { "Tudo em maiúsculas", new[] { "All caps", "Todo en mayúsculas", "Tout en majuscules", "Alles in Großbuchstaben", "Tutto maiuscolo", "Всё прописными", "すべて大文字", "모두 대문자", "全部大写" } },
        { "Fonte", new[] { "Font", "Fuente", "Police", "Schriftart", "Carattere", "Шрифт", "フォント", "글꼴", "字体" } },
        { "Grossura", new[] { "Weight", "Grosor", "Graisse", "Schriftstärke", "Spessore", "Насыщенность", "太さ", "굵기", "字重" } },
        { "Fontes do relógio", new[] { "Clock fonts", "Fuentes del reloj", "Polices de l'horloge", "Schriften der Uhr", "Caratteri dell'orologio", "Шрифты часов", "時計のフォント", "시계 글꼴", "时钟字体" } },
        { "Fontes do Windows", new[] { "Windows fonts", "Fuentes de Windows", "Polices de Windows", "Windows-Schriften", "Caratteri di Windows", "Шрифты Windows", "Windows のフォント", "Windows 글꼴", "Windows 字体" } },
        { "Bem fina", new[] { "Thin", "Muy fina", "Très fin", "Sehr dünn", "Sottilissimo", "Тонкий", "極細", "아주 얇게", "极细" } },
        { "Extra leve", new[] { "Extra light", "Extraligera", "Extra-léger", "Extraleicht", "Extra leggero", "Сверхлёгкий", "特細", "매우 가늘게", "特细" } },
        { "Leve", new[] { "Light", "Ligera", "Léger", "Leicht", "Leggero", "Лёгкий", "細字", "가늘게", "细体" } },
        { "Normal", new[] { "Regular", "Normal", "Normal", "Normal", "Normale", "Обычный", "標準", "보통", "常规" } },
        { "Média", new[] { "Medium", "Media", "Moyen", "Mittel", "Medio", "Средний", "中字", "중간", "中等" } },
        { "Seminegrito", new[] { "Semibold", "Seminegrita", "Demi-gras", "Halbfett", "Semigrassetto", "Полужирный", "中太", "약간 굵게", "半粗" } },
        { "Negrito", new[] { "Bold", "Negrita", "Gras", "Fett", "Grassetto", "Жирный", "太字", "굵게", "粗体" } },
        { "Extra negrito", new[] { "Extra bold", "Extranegrita", "Extra-gras", "Extrafett", "Extra grassetto", "Сверхжирный", "特太", "매우 굵게", "特粗" } },
        { "Preta", new[] { "Black", "Negra", "Noir", "Schwarz", "Nero", "Чёрный", "極太", "가장 굵게", "黑体" } },
        { "Cor", new[] { "Color", "Color", "Couleur", "Farbe", "Colore", "Цвет", "色", "색", "颜色" } },
        { "Código da cor", new[] { "Color code", "Código del color", "Code couleur", "Farbcode", "Codice colore", "Код цвета", "カラーコード", "색상 코드", "颜色代码" } },
        { "Outra cor…", new[] { "Other color…", "Otro color…", "Autre couleur…", "Andere Farbe…", "Altro colore…", "Другой цвет…", "その他の色…", "다른 색…", "其他颜色…" } },

        // O que cada linha pode mostrar
        { "Hora", new[] { "Time", "Hora", "Heure", "Uhrzeit", "Ora", "Время", "時刻", "시간", "时间" } },
        { "Hora com segundos", new[] { "Time with seconds", "Hora con segundos", "Heure avec secondes", "Uhrzeit mit Sekunden", "Ora con i secondi", "Время с секундами", "時刻 (秒あり)", "초 포함 시간", "带秒的时间" } },
        { "Só as horas", new[] { "Hours only", "Solo las horas", "Heures seules", "Nur Stunden", "Solo le ore", "Только часы", "時のみ", "시만", "仅小时" } },
        { "Só os minutos", new[] { "Minutes only", "Solo los minutos", "Minutes seules", "Nur Minuten", "Solo i minuti", "Только минуты", "分のみ", "분만", "仅分钟" } },
        { "Só os segundos", new[] { "Seconds only", "Solo los segundos", "Secondes seules", "Nur Sekunden", "Solo i secondi", "Только секунды", "秒のみ", "초만", "仅秒" } },
        { "Dia da semana", new[] { "Day of the week", "Día de la semana", "Jour de la semaine", "Wochentag", "Giorno della settimana", "День недели", "曜日", "요일", "星期" } },
        { "Dia da semana curto", new[] { "Short day of the week", "Día de la semana corto", "Jour de la semaine abrégé", "Wochentag kurz", "Giorno della settimana breve", "День недели кратко", "曜日 (短縮)", "짧은 요일", "星期（简写）" } },
        { "Data", new[] { "Date", "Fecha", "Date", "Datum", "Data", "Дата", "日付", "날짜", "日期" } },
        { "Data sem o ano", new[] { "Date without the year", "Fecha sin el año", "Date sans l'année", "Datum ohne Jahr", "Data senza anno", "Дата без года", "日付 (年なし)", "연도 없는 날짜", "不含年份的日期" } },
        { "Data em números", new[] { "Date in numbers", "Fecha en números", "Date en chiffres", "Datum in Zahlen", "Data in numeri", "Дата цифрами", "日付 (数字)", "숫자 날짜", "数字日期" } },
        { "Só o dia", new[] { "Day only", "Solo el día", "Jour seul", "Nur Tag", "Solo il giorno", "Только день", "日のみ", "일만", "仅日" } },
        { "Só o mês", new[] { "Month only", "Solo el mes", "Mois seul", "Nur Monat", "Solo il mese", "Только месяц", "月のみ", "월만", "仅月" } },
        { "Só o ano", new[] { "Year only", "Solo el año", "Année seule", "Nur Jahr", "Solo l'anno", "Только год", "年のみ", "연도만", "仅年" } },
        { "Temperatura", new[] { "Temperature", "Temperatura", "Température", "Temperatur", "Temperatura", "Температура", "気温", "기온", "温度" } },
        { "Como está o tempo", new[] { "Current weather", "Estado del tiempo", "Temps actuel", "Aktuelles Wetter", "Tempo attuale", "Погода сейчас", "現在の天気", "현재 날씨", "当前天气" } },
        { "Sensação térmica", new[] { "Feels like", "Sensación térmica", "Température ressentie", "Gefühlte Temperatur", "Temperatura percepita", "Ощущаемая температура", "体感温度", "체감 온도", "体感温度" } },
        { "Sensação {sensacao}", new[] { "Feels like {sensacao}", "Sensación {sensacao}", "Ressenti {sensacao}", "Gefühlt {sensacao}", "Percepita {sensacao}", "Ощущается {sensacao}", "体感 {sensacao}", "체감 {sensacao}", "体感 {sensacao}" } },
        { "Máxima e mínima de hoje", new[] { "Today's high and low", "Máxima y mínima de hoy", "Maximale et minimale du jour", "Höchst- und Tiefstwert heute", "Massima e minima di oggi", "Максимум и минимум за день", "今日の最高と最低", "오늘 최고 및 최저", "今日最高和最低" } },
        { "Chance de chuva hoje", new[] { "Chance of rain today", "Probabilidad de lluvia hoy", "Risque de pluie aujourd'hui", "Regenwahrscheinlichkeit heute", "Probabilità di pioggia oggi", "Вероятность дождя сегодня", "今日の降水確率", "오늘 비 올 확률", "今日降雨概率" } },
        { "Chuva {chuva}", new[] { "Rain {chuva}", "Lluvia {chuva}", "Pluie {chuva}", "Regen {chuva}", "Pioggia {chuva}", "Дождь {chuva}", "降水 {chuva}", "비 {chuva}", "降雨 {chuva}" } },
        { "Cidade", new[] { "City", "Ciudad", "Ville", "Stadt", "Città", "Город", "都市", "도시", "城市" } },
        { "Saudação", new[] { "Greeting", "Saludo", "Salutation", "Begrüßung", "Saluto", "Приветствие", "あいさつ", "인사말", "问候语" } },

        // Saudação e clima
        { "Boa madrugada", new[] { "Good evening", "Buenas noches", "Bonsoir", "Guten Abend", "Buonasera", "Доброй ночи", "こんばんは", "안녕하세요", "夜深了" } },
        { "Bom dia", new[] { "Good morning", "Buenos días", "Bonjour", "Guten Morgen", "Buongiorno", "Доброе утро", "おはようございます", "좋은 아침입니다", "早上好" } },
        { "Boa tarde", new[] { "Good afternoon", "Buenas tardes", "Bon après-midi", "Guten Tag", "Buon pomeriggio", "Добрый день", "こんにちは", "좋은 오후입니다", "下午好" } },
        { "Boa noite", new[] { "Good evening", "Buenas noches", "Bonsoir", "Guten Abend", "Buonasera", "Добрый вечер", "こんばんは", "좋은 저녁입니다", "晚上好" } },
        { "Céu limpo", new[] { "Clear sky", "Cielo despejado", "Ciel dégagé", "Klarer Himmel", "Cielo sereno", "Ясно", "快晴", "맑음", "晴" } },
        { "Quase limpo", new[] { "Mostly clear", "Mayormente despejado", "Plutôt dégagé", "Überwiegend klar", "Quasi sereno", "Преимущественно ясно", "晴れ", "대체로 맑음", "大部晴朗" } },
        { "Parcialmente nublado", new[] { "Partly cloudy", "Parcialmente nublado", "Partiellement nuageux", "Teilweise bewölkt", "Parzialmente nuvoloso", "Переменная облачность", "晴れ時々曇り", "구름 조금", "局部多云" } },
        { "Nublado", new[] { "Overcast", "Nublado", "Couvert", "Bedeckt", "Coperto", "Пасмурно", "曇り", "흐림", "阴" } },
        { "Neblina", new[] { "Fog", "Niebla", "Brouillard", "Nebel", "Nebbia", "Туман", "霧", "안개", "雾" } },
        { "Garoa", new[] { "Drizzle", "Llovizna", "Bruine", "Nieselregen", "Pioviggine", "Морось", "霧雨", "이슬비", "毛毛雨" } },
        { "Chuva fraca", new[] { "Light rain", "Lluvia débil", "Pluie faible", "Leichter Regen", "Pioggia debole", "Небольшой дождь", "小雨", "약한 비", "小雨" } },
        { "Chuva", new[] { "Rain", "Lluvia", "Pluie", "Regen", "Pioggia", "Дождь", "雨", "비", "雨" } },
        { "Chuva forte", new[] { "Heavy rain", "Lluvia fuerte", "Forte pluie", "Starker Regen", "Pioggia forte", "Сильный дождь", "大雨", "강한 비", "大雨" } },
        { "Chuva gelada", new[] { "Freezing rain", "Lluvia helada", "Pluie verglaçante", "Gefrierender Regen", "Pioggia gelata", "Ледяной дождь", "着氷性の雨", "어는 비", "冻雨" } },
        { "Pancadas fracas", new[] { "Light showers", "Chubascos débiles", "Averses faibles", "Leichte Schauer", "Rovesci deboli", "Небольшой ливень", "弱いにわか雨", "약한 소나기", "小阵雨" } },
        { "Pancadas de chuva", new[] { "Showers", "Chubascos", "Averses", "Regenschauer", "Rovesci", "Ливень", "にわか雨", "소나기", "阵雨" } },
        { "Pancadas fortes", new[] { "Heavy showers", "Chubascos fuertes", "Fortes averses", "Starke Schauer", "Rovesci forti", "Сильный ливень", "激しいにわか雨", "강한 소나기", "强阵雨" } },
        { "Trovoadas", new[] { "Thunderstorms", "Tormentas", "Orages", "Gewitter", "Temporali", "Гроза", "雷雨", "뇌우", "雷暴" } },
        { "Trovoadas com granizo", new[] { "Thunderstorms with hail", "Tormentas con granizo", "Orages avec grêle", "Gewitter mit Hagel", "Temporali con grandine", "Гроза с градом", "雹を伴う雷雨", "우박을 동반한 뇌우", "雷暴伴冰雹" } },
        { "Neve", new[] { "Snow", "Nieve", "Neige", "Schnee", "Neve", "Снег", "雪", "눈", "雪" } },
    };
}
