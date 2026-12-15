# JacqGame

## Como baixar e jogar no Windows x64

1. Se recebeu **JacqGame-Windows-x64.zip**, extraia o arquivo inteiro. Para baixar pelo GitHub, escolha **Code → Download ZIP** e extraia o repositório.
2. Abra a pasta **00-Build-Windows** e execute [JacqGame.exe](00-Build-Windows/JacqGame.exe).
3. Clique em **Iniciar nova partida**. Use **Esc** para pausar e ajustar a música ou os efeitos.

Mantenha todos os arquivos e subpastas juntos. O jogo roda sem instalar a Unity. Se estiver vendo o conteúdo dentro do ZIP, use **Extrair tudo** antes de abrir o executável.

## História

Uma pessoa foi envenenada no palácio. Maomao, uma apotecária, precisa reunir os ingredientes de um antídoto. Enquanto ela procura ervas, Jinshi parte em busca de flores raras. Os dois se reencontram no caminho de volta, onde ainda faltam as raízes medicinais.

## Controles

| Tecla | Ação |
| --- | --- |
| A / D ou ← / → | Andar |
| Shift + direção | Correr enquanto houver energia |
| Espaço | Pular e sair da escada |
| W / S | Subir ou descer na escada |
| E | Preparar o antídoto na bancada da última fase |
| Esc | Pausar ou continuar |

## Campanha

| Fase | Personagem | Meta | Como concluir |
| --- | --- | --- | --- |
| 1 · Ervas do palácio | Maomao | 16 de 24 ervas | Chegue à saída à direita na vila. |
| 2 · Flores do jardim | Jinshi | 18 de 24 flores | Atravesse o jardim até o portão à direita. |
| 3 · Retorno ao palácio | Maomao | 20 de 24 raízes | Passe por Jinshi e pressione **E** perto da bancada, no fim do caminho. |

Cada ingrediente vale **100 pontos**. As quatro variações de cada fase contam para a mesma meta. Os itens extras aumentam a pontuação. Se chegar à bancada sem raízes suficientes, a mensagem indica quantas faltam.

- **Inimigos** — Javalis patrulham devagar, cães imperiais correm e corvos vigiam o ar. Pule sobre o inimigo em queda para derrotá-lo, ganhar 200 pontos e receber impulso. O contato lateral causa dano.
- **Vidas e checkpoints** — Comece com três corações. As lanternas marcam pontos de retorno. Chocolates recuperam um coração até o máximo de três. Perder a última vida encerra a partida.
- **Energia** — A corrida consome energia. Ande ou pare para recuperá-la. Frascos restauram 40 unidades.
- **Progresso** — Vidas e pontos seguem para a fase seguinte. A meta de ingredientes recomeça em cada fase. Reiniciar a fase pelo menu descarta o progresso daquela tentativa.

## Abrir o projeto na Unity

1. Instale a Unity **6000.5.8f1** pelo Unity Hub. Para exportar para Windows, inclua o suporte de build Windows x64.
2. No Hub, adicione a pasta [JacqGame](JacqGame/), que contém `Assets`, `Packages` e `ProjectSettings`.
3. Aguarde a importação, abra `Assets/Scenes/Campaign/PalaceInvestigation.unity` e pressione **Play**.
4. Para reproduzir a campanha de produção, use o perfil Windows x64 com **Development Build** desmarcado e apenas as cenas `PalaceInvestigation`, `OutsideExploration` e `PalaceReturn`, nessa ordem.

As cenas já estão montadas. Os geradores de campanha podem sobrescrever personalizações. A Sandbox é uma cena técnica separada.

## Tecnologias e créditos

Projeto acadêmico de plataforma 2D em C#, Unity 6.5, Universal Render Pipeline 2D, Physics 2D, Input System, Unity UI e Unity Test Framework.

Personagens e universo inspirados em *Diários de uma Apotecária* (*The Apothecary Diaries*), de Natsu Hyūga. As artes fornecidas para o projeto, os objetos da vila, os efeitos sintetizados e a trilha instrumental original *Jardim ao Amanhecer* estão descritos em [ART_SOURCES.md](ART_SOURCES.md).

Consulte [DEVELOPMENT.md](DEVELOPMENT.md) para o histórico e as validações e [REQUIREMENTS.md](REQUIREMENTS.md) para os requisitos acadêmicos.
