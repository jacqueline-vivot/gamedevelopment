# Planejamento de desenvolvimento

## Escopo desta etapa

Infraestrutura técnica reutilizável para um jogo de plataforma 2D em C#, Unity
6.5 (6000.5.8f1), Universal 2D/URP. Referências: `AGENTS.md` e
`REQUIREMENTS.md` da raiz. Inspeção realizada em 06/12/2026 na branch `luan`,
com árvore de trabalho inicialmente limpa.

O planejamento inicial organizou diretórios e documentou decisões propostas.
A primeira implementação funcional está descrita na seção de progresso abaixo;
os demais sistemas continuam propostas para etapas posteriores. Não foram
definidas identidade visual, narrativa ou personagens definitivos.

## Progresso: primeira etapa funcional

Implementação em 06/12/2026, na branch `luan`:

- `Scripts/Input/PlayerInputReader.cs`: utiliza uma cópia de runtime do asset
  existente `InputSystem_Actions`, apenas com Move, Jump e Sprint habilitados.
  Guarda o instante do pulo entre updates de input e física, limpa solicitações
  ao perder foco/desabilitar e não altera o asset original.
- `Scripts/Player/PlayerController2D.cs`: motor com Rigidbody2D e CapsuleCollider2D,
  velocidades de caminhada/corrida/escalada, impulso de pulo e escala de gravidade
  configuráveis no Inspector. Física em FixedUpdate, rotação física bloqueada.
  O impulso é em N.s; a massa padrão 1 mantém o valor equivalente à velocidade
  vertical inicial. A gravidade efetiva depende também de Physics 2D/Gravity.
- Chão verificado por cast do corpo para baixo, máscara de layers, distância e
  normal mínima de contato; triggers e paredes não contam como piso. Um pulo
  consome a tolerância de chão (coyote time, 0,12 s) e o pedido pendente
  (jump buffer, 0,15 s), impedindo pulos repetidos no ar.
- `Scripts/Player/ClimbArea2D.cs`: sinaliza BoxCollider2D trigger. A regra escolhida
  nesta etapa é uma área de escada: W/S inicia escalada, soltar mantém a posição
  vertical, sair restaura gravidade. Espaço pula da área; manter W após esse pulo
  não reativa escalada até soltar o eixo vertical ou sair da área. Áreas sobrepostas
  e triggers desabilitados são consultados por overlap, sem contadores de callbacks.
- `Scripts/Camera/CameraFollow2D.cs`: SmoothDamp em LateUpdate, alvo/offset/tempo
  configuráveis e posição inicial alinhada ao jogador. Limites de fase permanecem
  planejados e não fazem parte deste pedido.
- `Scenes/Sandbox/Sandbox.unity`: cena salva pela própria Unity com jogador
  retangular provisório, dois trechos de chão separados por um vão, duas plataformas
  intermediárias, plataforma elevada junto da área de escalada e câmera ortográfica.
- `Prefabs/SandboxPlayer.prefab`: jogador com física contínua, interpolação e
  referências atribuídas. `Settings/SandboxPhysics.physicsMaterial2D` elimina
  atrito e restituição do jogador para evitar aderência lateral nas plataformas.
  `Sprites/SandboxSquare.png` é um quadrado branco gerado de 16×16 pixels;
  cores em tons de cinza distinguem geometria, jogador e trigger sem definir estilo.
- `Scripts/Editor/SandboxSceneBuilder.cs`: menu `JacqGame > Sandbox > Create or Open`.
  Abre a cena existente; se ausente, gera e salva cena/prefab/elementos provisórios.
  Não sobrescreve o prefab existente nem altera Build Profiles, Input Actions ou
  dependências. A validação interna confere referências e componentes, não gameplay.
- Assemblies separam código de runtime, Editor e testes. Testes de Play Mode em
  `Assets/Tests/PlayMode/PlayerMovementTests.cs` usam o prefab real e teclado virtual
  em uma região isolada, sem editar os assets de origem. O menu
  `JacqGame > Sandbox > Run Movement Tests` executa a suíte e grava resultados
  em `JacqGame/Logs/SandboxPlayModeResults.xml` (ignorado pelo Git).

Não há animações, HUD, vidas, dano, coleta, transições de fase ou reaparecimento.
As etapas 1 a 4 da tabela de planejamento foram parcialmente atendidas: o motor,
a câmera e a escalada estão escritos; animações, limites da câmera, validação de
gamepad e resolução da divergência de pacotes ainda não estão concluídos.

### Como testar manualmente

1. Abrir `JacqGame/` na Unity 6000.5.8f1, aguardar compilação e conferir o Console.
   Não aceitar atualização de dependências para este teste. A divergência URP
   descrita abaixo permanece intencionalmente sem alteração.
2. Abrir `Assets/Scenes/Sandbox/Sandbox.unity`, ou usar o menu Create or Open.
   A cena não foi adicionada à lista de build; para testar no Editor basta abri-la.
3. Selecionar Sandbox Player (ou seu prefab): conferir velocidades 5/8/4,
   jump impulse 12, gravity scale 3, coyote time 0,12 e jump buffer 0,15.
   Chão/plataformas estão na layer Default; nenhum ajuste de layer é necessário.
4. Entrar em Play e clicar na Game View para dar foco. A/D ou setas movem;
   Shift esquerdo + direção corre; Espaço pula. Soltar e pressionar Espaço no ar
   não deve criar outro pulo. Manter Espaço não deve produzir pulos automáticos.
   O asset também possui bindings de gamepad, ainda sujeitos à validação física.
5. Nas bordas das plataformas e do vão à direita, pressionar Espaço logo após
   perder apoio para experimentar coyote time. Repetir após mais de 0,12 s:
   o pulo deve ser recusado. Perto do chão, pressionar e soltar Espaço até 0,15 s
   antes de aterrissar: o pedido deve disparar no contato. Fora dessa janela,
   o pedido deve expirar. Ajustar as janelas no Inspector para comparação.
6. Na faixa vertical translúcida em X=6, usar W/S para subir/descer. Soltar W/S
   deve interromper o deslocamento vertical; mover-se lateralmente para fora
   restaura a queda. Usar Espaço durante a escalada e testar a saída por cima
   para a plataforma. Fora do trigger, W/S não deve permitir voo.
7. Observar acompanhamento suave da câmera, ausência de rotação do jogador e
   colisões nas plataformas. Testar perda/retorno de foco e desativar/reativar
   o controlador para conferir limpeza do input e restauração de gravidade.
8. Ao cair no vão, parar e reiniciar Play para voltar ao início; não há sistema de
   morte/reaparecimento nesta etapa. Testar também em diferentes taxas de frames.
9. Para repetir verificações automatizadas, usar Run Movement Tests e consultar o
   XML/Console; também é possível executar a assembly JacqGame.PlayModeTests pela
   janela Test Runner em PlayMode. Nenhum teste de build foi incluído ou executado.

### Verificação separada do URP

O manifest permanece em **17.6.0** e o lock em **17.5.0**. A instalação local
`6000.5.8f1/Editor/Data/Resources/PackageManager/BuiltInPackages/` e o cache do
projeto declaram URP **17.5.0**, compatível com o registro do lock. Isso confirma
a origem local de 17.5.0, mas não autoriza corrigir o manifest. Os dois arquivos
de dependências foram preservados. Qualquer alinhamento futuro requer autorização.

### Verificações executadas nesta implementação

- A geração batch foi tentada com `-noUpm` e terminou com código 1: o projeto já
  estava aberto na Unity. Nenhum lock foi apagado e o Editor não foi fechado.
- A Sandbox foi gerada e salva pelo menu na instância existente da Unity 6000.5.8f1.
  A validação de configuração serializada terminou sem exceção.
- Compilação realizada pela Unity 6000.5.8f1: assemblies de runtime, Editor e testes
  geradas, sem erros C# no log. Avisos iniciais de API obsoleta na busca de objetos
  do gerador foram corrigidos usando FindAnyObjectByType.
- Primeira suíte de Play Mode: 6 testes aprovados e 1 falha no teste de câmera,
  que não aguardava a publicação do Transform de um Rigidbody2D interpolado.
  O teste foi ajustado para aguardar passos de física. Segunda execução completa:
  **7 testes aprovados, 0 falhas**, registrada no XML em 06/12/2026, 00:28:31
  (America/Sao_Paulo). Cobertura: A/D e setas, corrida, parada e rotação bloqueada;
  pulo e bloqueio de segundo pulo aéreo; coyote time e expiração; buffer na chegada
  ao chão; escalada com triggers sobrepostos e restauração de gravidade; pulo
  saindo da escalada e desativação do controlador; acompanhamento suave da câmera.
- Inspeção visual da Sandbox em Play Mode: retângulo do jogador, chão, plataformas
  e área de escalada renderizados com a câmera ortográfica. Play foi encerrado ao
  final. Essa inspeção não substitui os testes manuais detalhados acima.
- Verificação estática de metadados: assets com `.meta` correspondente e GUIDs
  únicos; dependências, Input Actions e cena original sem alterações no diff.
  `git diff --check` sem erros de whitespace nos arquivos rastreados.
- Build e testes com controle físico, plataformas de entrega e diferentes taxas
  de frames permanecem pendentes.

## Diagnóstico inicial do repositório (antes da implementação)

- Projeto Unity em `JacqGame/`; `Assets/`, `Packages/` e `ProjectSettings/`
  versionados. O `.gitignore` exclui caches, temporários, builds e arquivos de IDE.
- Inicialmente, Assets continha apenas `Scenes/` e `Settings/`. Não há scripts C#,
  prefabs de gameplay, sprites, animações, áudio ou interface próprios.
- `Scenes/SampleScene.unity` contém Main Camera e Global Light 2D. É a única cena
  habilitada em `ProjectSettings/EditorBuildSettings.asset`; não há jogador nem
  EventSystem nessa cena. `Settings/Scenes/URP2DSceneTemplate.unity` é o template.
- `Settings/` reúne o asset de ações, renderer 2D, pipeline, perfil de volume,
  configurações globais de URP e template de cena. Esses assets foram preservados.
- Os níveis de qualidade referenciam `UniversalRP.asset`, que referencia
  `Renderer2D.asset`. O pipeline global de Graphics está vazio; há override nos
  níveis de qualidade. Confirmar o resultado no Editor antes do primeiro teste.
- Input System 1.20.0 consta no manifest e no lock. uGUI 2.5.0 e Unity Test
  Framework 1.7.0 também estão declarados. Cinemachine não está declarado;
  a proposta inicial de câmera não exige nova dependência.
- Há uma divergência prévia: o manifest solicita URP 17.6.0, enquanto o lock
  registra URP 17.5.0 (e dependências de renderização nessa versão). Não foi
  corrigida nesta etapa; verificar a resolução no Package Manager com a Unity
  6000.5.8f1 antes de implementar. Não atualizar pacotes sem necessidade.
- `TagManager.asset` ainda tem layers e sorting layers padrão. `README.md` está
  vazio; preencher instruções de uso e entrega quando houver uma versão jogável.

## Organização de Assets

```text
JacqGame/Assets/
  Scripts/
    Core/           # composição e estado da sessão
    Input/          # adaptação do Input System
    Player/         # movimentação, sensores e apresentação do jogador
    Camera/         # acompanhamento e limites
    Health/         # vidas e dano
    Collectibles/   # coleta e recompensas
    Levels/         # contexto da fase e transições
    UI/             # apresentação de HUD e telas
  Prefabs/          # objetos reutilizáveis; subdividir conforme surgirem
  Scenes/
    SampleScene.unity  # cena existente preservada
    Sandbox/        # futura cena técnica de validação
    Levels/         # futuras 3 a 5 fases
  Sprites/          # imagens de gameplay, sem estilo definido
  Animations/       # clips e Animator Controllers
  Audio/
    Music/
    SFX/
  UI/               # assets visuais de interface; scripts ficam em Scripts/UI
  Settings/         # configurações existentes; futuros dados de configuração
```

Diretórios novos possuem `.meta` com GUID próprio e `.gitkeep` nas folhas vazias
para que o Git preserve a estrutura. Não mover os assets existentes nesta etapa.
Movimentações futuras devem levar seus `.meta` junto, preferencialmente no Editor.
Assets externos, quando necessários, devem ter origem, licença e créditos
registrados; nenhuma seleção de arte ou áudio foi feita agora.

## Análise do Input System

### Estado inicial (antes da implementação)

- `ProjectSettings.asset` registra `activeInputHandler: 1`, usando o novo Input
  System. A presença do arquivo legado `InputManager.asset` não significa que
  exista integração com gameplay pelo sistema antigo.
- `Settings/InputSystem_Actions.inputactions` está registrado como asset de ações
  do projeto em `EditorBuildSettings.asset`, por GUID correspondente ao seu `.meta`.
- Há dois mapas: `Player` e `UI`. A geração de wrapper C# está desativada
  (`generateWrapperCode: 0`). Não há consumidor próprio dessas ações em Assets.
- Esquemas existentes: Keyboard&Mouse, Gamepad, Touch, Joystick e XR. O esquema
  Keyboard&Mouse exige teclado e mouse. Isso é configuração do template, não
  comprovação de suporte completo a todos esses dispositivos.

| Ação Player | Configuração observada | Uso proposto |
| --- | --- | --- |
| Move | Value/Vector2; WASD, setas, stick de gamepad, joystick e XR | Eixo X para andar/correr; eixo Y reservado para escalar |
| Jump | Button; espaço, botão sul do gamepad, botão secundário XR | Solicitação de pulo |
| Sprint | Button; Shift esquerdo, clique no stick esquerdo, gatilho XR | Corrida enquanto pressionado |
| Look, Attack, Interact, Crouch, Previous, Next | Ações do template; Interact possui Hold | Sem consumidor planejado nesta etapa; presença não autoriza essas mecânicas |

O mapa UI inclui Navigate, Submit, Cancel, Point, Click, RightClick, MiddleClick,
ScrollWheel e pose/orientação de dispositivo rastreado. Não há ação Pause em
Player. Não há ação específica Climb; a proposta é aproveitar Move.y quando
houver uma superfície escalável válida. O significado de escalar (por exemplo,
escada ou parede) precisa ser definido antes de implementar essa habilidade.

### Integração proposta

- Priorizar teclado/mouse e gamepad nos testes iniciais. Touch, joystick e XR
  permanecem configurações existentes, sem compromisso de suporte ou expansão.
- Criar futuramente `PlayerInputReader`, com referências serializadas
  `InputActionReference` para Move, Jump e Sprint, sem exigir wrapper gerado.
  Ele será o único consumidor de input do jogador; não combinar leitura direta,
  PlayerInput e wrapper para a mesma ação.
- Capturar valores e eventos de entrada durante os updates do Input System;
  armazenar solicitações de pulo até seu consumo pelo motor no passo de física.
  Limpar estados ao desativar o leitor ou trocar de contexto, evitando entrada presa.
- Habilitar/desabilitar as ações sob responsabilidade do leitor, com inscrição e
  remoção simétricas de callbacks. A composição da sessão coordena gameplay e UI.
- Usar uGUI e `InputSystemUIInputModule` no futuro EventSystem. UI.Cancel permanece
  navegação de interface; uma eventual pausa exigirá escopo e binding próprios.
- Não modificar o asset de ações nesta fase. Validar foco, conexão de controle e
  desativação do jogador antes de considerar a integração concluída.

## Arquitetura proposta

Preferir componentes pequenos, composição por referências no Inspector e eventos
C# locais. Evitar um gerenciador único responsável por todos os sistemas,
singletons globais, buscas por nome a cada frame e barramentos genéricos precoces.
Configuração editável pode usar ScriptableObjects quando houver reutilização;
vidas, pontuação e estado de fase permanecem em instâncias de runtime, sem
modificar assets de configuração durante o jogo.

| Sistema / localização | Componentes propostos e responsabilidade | Integração |
| --- | --- | --- |
| Sessão / Core | `GameSession`: vidas restantes, pontuação, itens e estado da partida; composição explícita dos serviços | Notifica mudanças; sobrevive à troca de fase com ciclo de vida definido e proteção contra duplicatas |
| Movimento / Player | `PlayerMotor2D`: Rigidbody2D e colisores; `GroundSensor2D`: contato com chão; estado mínimo de chão/ar/escalada | Recebe intenção do leitor, aplica física em FixedUpdate e expõe estado para animação |
| Escalada / Player | `ClimbSensor2D`: detecta área/superfície escalável; motor controla entrada/saída e restaura gravidade | Move.y só atua quando escalada válida; definir regras antes da implementação |
| Animação / Player | `PlayerAnimationPresenter`: traduz velocidade e estado para parâmetros do Animator | Observa motor e dano; animação não governa física |
| Câmera / Camera | `CameraFollow2D`: acompanha alvo em LateUpdate, mantém Z e limita posição à área da fase | Referência ao jogador e limites fornecidos pelo contexto da fase; snap no reaparecimento |
| Vidas e dano / Health | `PlayerLifeController`: aceita dano, controla invulnerabilidade temporária e emite morte; `DamageSource2D`: solicita dano | Sessão é a única dona da contagem de vidas; morte provoca uma única perda e reinício ou fim da partida |
| Coletáveis / Collectibles | `Collectible2D`: valida jogador, consome uma vez e informa recompensa; configuração de valor e tipo | Sessão soma pontuação/itens; evento dispara feedback; sem referência direta ao HUD |
| Fases / Levels | `LevelContext`: ponto inicial, limites e referências locais; `LevelFlowController`: carrega/reinicia e avança; `LevelExit2D`: conclusão | Sequência configurada de cenas, sem depender de nomes fixos ou índices espalhados |
| Interface / UI | `HUDPresenter` e telas de resultado: apresentam vidas, pontos e itens, encaminham comandos de reinício | Assinam eventos e leem estado inicial da sessão; não alteram regras de dano/coleta |

Fluxo principal: Input → motor → estado/animação/câmera. Perigo → dano aceito →
morte → sessão reduz vidas → fluxo de fase reinicia ou mostra fim da partida.
Coleta → sessão atualiza pontos/itens → HUD e feedback recebem eventos.

### Regras propostas para manter os sistemas consistentes

- Primeira versão: cada dano aceito consome uma vida através do fluxo de morte;
  não adicionar barra de HP independente sem requisito. Invulnerabilidade e
  bloqueio durante morte/transição evitam múltiplas perdas por contato contínuo.
- Reaparecer inicialmente no ponto de início da fase; checkpoints não fazem parte
  desta etapa. Zerar velocidade e entrada pendente, restaurar estado de movimento
  e reposicionar a câmera durante o reinício.
- Pontos e itens serão acumulados por fase e na sessão. Proposta: ao morrer,
  descartar o progresso da tentativa atual e recarregar seus coletáveis; ao
  concluir, consolidar uma única vez no total da sessão. Isso evita duplicar
  recompensas entre tentativas. Validar essa regra antes de implementá-la.
- Ao iniciar nova partida, restaurar vidas configuradas e zerar totais. Sem
  persistência em disco nesta proposta. Ao trocar de cena, remover assinaturas
  e referências aos objetos destruídos.
- Feedback visual/sonoro de pulo, dano e coleta observa eventos específicos.
  Preparar pontos de integração; escolher sons, sprites e efeitos apenas depois.
- Separar conclusão da fase de conclusão da partida. Na última fase, o fluxo
  apresenta o resultado sem tentar carregar um índice inexistente.

## Ordem de implementação e critérios de conclusão

Cada etapa abaixo depende das anteriores necessárias e exige nova implementação;
nenhuma está concluída só por constar neste documento.

| Ordem | Entrega futura | Verificação mínima |
| --- | --- | --- |
| 1 | Validar versão/pacotes e criar cena técnica neutra em Sandbox; configurar física e input | Editor sem erros, teclado/gamepad reconhecidos e referências válidas |
| 2 | Andar, correr e pular com motor 2D, sensor de chão e prefab do jogador | Velocidades configuráveis, colisões estáveis, sem pulo aéreo indevido; testar taxas de frames distintas |
| 3 | Câmera com acompanhamento e limites | Alvo estável, bordas respeitadas considerando tamanho da câmera e proporção da tela |
| 4 | Definir regra e implementar escalada; expor estado para animações de movimento | Entrada/saída previsíveis, gravidade restaurada, sem movimento preso ao sair ou morrer |
| 5 | Sessão, vidas, dano, morte e reinício | Um contato válido perde uma vida; proteção contra duplicação; zero vidas encerra a partida |
| 6 | Coletáveis, pontuação e contagem de itens | Coleta única; totais corretos após morte, reinício e conclusão |
| 7 | Fluxo de fases e integração da sessão entre cenas | Início correto, sequência configurada, reinício e última fase sem duplicar sessão/jogador |
| 8 | HUD, telas de resultado e pontos de feedback visual/sonoro | HUD reflete estado inicial e eventos; interface funciona com teclado/mouse e gamepad |
| 9 | Integrar e validar a base reutilizável em build | Ciclo completo de partida; ausência de referências perdidas e de erros no Console |

Após essa base, planejar separadamente as 3 a 5 fases, progressão de dificuldade,
obstáculos e desafios exigidos. Arte, animações finais (incluindo inimigos), trilha,
sons e créditos continuam requisitos futuros; isso não autoriza implementar
combate ou IA agora. Relatório PDF, executável compactado, fontes/assets no GitHub,
prints, README e pitch de até 4 minutos devem ser tratados na preparação da
entrega. Identidade visual e narrativa permanecem em aberto.

## Configurações manuais futuras na Unity

1. Abrir `JacqGame/` com 6000.5.8f1, aguardar importação e verificar no Package
   Manager a divergência manifest/lock; registrar qualquer resolução necessária.
2. Conferir o renderer 2D por nível de qualidade e o asset de ações do projeto.
   A configuração atual de Input System deve ser mantida durante a validação.
3. Quando criar o jogador, configurar Rigidbody2D, Collider2D, travamento de rotação
   e interpolação; atribuir referências de input e sensores no Inspector.
4. Criar layers de física para Player, Ground, Climbable, Hazard e Collectible
   quando forem usadas; definir matriz de colisão e máscaras de sensores. Sorting
   layers serão escolhidas conforme a composição exigir, sem definir estética.
5. Configurar câmera ortográfica, alvo e limites; preparar contexto e início de
   cada fase. Cenas futuras só entram nos Build Profiles quando existirem.
6. Quando implementar interface, criar Canvas com escala de referência, HUD e um
   EventSystem com InputSystemUIInputModule ligado ao mapa UI, com seleção inicial
   para navegação por gamepad. Atribuir dependências explicitamente.
7. Ao implementar animação/áudio, ligar presenters aos eventos e configurar
   clips, parâmetros do Animator e AudioSources; sem referências a assets finais
   nesta etapa. Conectar os efeitos exigidos de pulo, dano e coleta.

## Validação da etapa inicial de planejamento (histórico)

Verificação estática dos arquivos de versão, pacotes, ações, cenas, renderização,
branch e estado Git. A estrutura nova deve ter metadados únicos e nenhuma alteração
nos arquivos previamente versionados. Validar whitespace com `git diff --check`.

Não foram executados Editor Unity, Play Mode, testes de runtime ou build. Portanto,
resolução efetiva de pacotes, renderização e funcionamento dos dispositivos ainda
precisam de validação no Editor. Nas implementações futuras, usar Edit Mode para
regras de contagem/reset e Play Mode para física, input, triggers e ciclo de cenas;
concluir com um build da plataforma de entrega, ainda a definir.

Nenhum commit, push, merge, reset ou rebase faz parte desta etapa. Trabalhar na
branch `luan`; preservar todos os `.meta` existentes e respeitar o `.gitignore`.
