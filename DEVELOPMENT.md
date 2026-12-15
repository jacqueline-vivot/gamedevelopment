# Planejamento de desenvolvimento

## Revisão final da campanha e dos menus — 15/12/2026

Esta revisão substitui o pacote Windows registrado na seção anterior.
Nas três cenas da campanha foram desativados os quatro blocos vermelhos por
fase, incluindo a área de dano. A proteção de queda continua ativa. As
12 poções de energia ficavam sob plataformas baixas. Cada uma passou 14
unidades para a esquerda, em chão livre, mantendo Y=0,65. Posições X finais
arredondadas a duas casas decimais:

| Fase | Poção 1 | Poção 2 | Poção 3 | Poção 4 |
| --- | ---: | ---: | ---: | ---: |
| Ervas | 80,67 | 265,02 | 449,37 | 633,71 |
| Flores | 80,25 | 268,15 | 456,05 | 643,95 |
| Raízes | 87,39 | 285,18 | 482,97 | 680,75 |

O frasco continua disponível quando a energia está cheia. A regra de
recuperação de 40 unidades não mudou. A ferramenta de extensão da campanha
recebeu as mesmas correções de posicionamento e de obstáculos, sem execução
do gerador. A Sandbox mantém os seus objetos de teste.

A tela inicial, pausa, fim de jogo e vitória compartilham a moldura floral
e os botões com detalhes dourados. A interface e o HUD usam Spectral SemiBold.
Licença em `JacqGame/Assets/Spectral-OFL.txt` e no diretório de distribuição.

Play Mode na cópia isolada da Unity 6000.5.8f1 em 15/12: 42 testes aprovados,
nenhuma falha ou teste ignorado (47,50 s). O teste adicional começa duas
unidades antes de cada frasco com energia reduzida e caminha sem pular.
Confere a coleta, o aumento de energia, a ausência dos obstáculos ativos,
a fonte e a moldura. Relatório local em `JacqGame/Logs/PalaceTests.xml`.

Windows x64 com BuildOptions.None, sem Development Build. Resumo de exportação
com zero erros e zero avisos em `JacqGame/Logs/PalaceExport.log`. O ZIP final
contém apenas `00-Build-Windows/` com 201 arquivos. CRC válido e comparação
byte a byte com os arquivos preparados para publicação. Tamanho de 51.983.391
bytes. SHA-256 `4194b417926d464405efb2b9eba12f53c71371475ec87f55119c7bdab955c031`.

O executável extraído acionou Iniciar nova partida, passou por Maomao, Jinshi
e Maomao e preparou o antídoto com E. Vitória com 72 ingredientes, 7.200
pontos, três vidas e saída 0. Registro em `JacqGame/Builds/PalaceCheck/Player.log`.
O verificador headless descrito abaixo foi usado novamente. O aviso de descarte
de ComputeBuffer ao fechar persiste. Aparência final em tela e áudio ouvido
ficam para conferência manual.

## Entrega Windows x64 — 15/12/2026

Esta seção substitui o estado de entrega descrito no histórico abaixo.
A versão de produção usa Unity 6000.5.8f1 e BuildOptions.None, com Development
Build desmarcado. Inclui apenas PalaceInvestigation, OutsideExploration e
PalaceReturn, nessa ordem. O menu inicial é criado na primeira cena.

- Objetivos definidos em Level01/02/03 com rótulos ERVAS, FLORES e RAÍZES,
  respectivamente 16, 18 e 20 de 24. Títulos ajustados à história do antídoto.
  O menu mostra JacqGame, com acentos corrigidos nos controles de som e pulo.
- Jardim ao Amanhecer, faixa instrumental original de 60 s, ligada ao GameAudio
  das três fases em loop. Fonte e créditos em ART_SOURCES.md.
- Os seis prefabs mantêm a arte do javali, do cão imperial e do corvo,
  movimento por poses e derrota de 0,6 s. Sem mudança no combate ou nos mapas.
- Para repetir a exportação no Editor, abra o perfil Windows x64, selecione
  somente as três cenas acima e use uma pasta de saída vazia. O antigo atalho
  de build de desenvolvimento inclui a Sandbox. Evite regenerar as fases.

### Validação da entrega

Suíte de Play Mode em cópia isolada, sem janelas, com entrada simulada
configurada para batchmode. 41/41 aprovados em 36,69 s, nenhuma falha ou
caso ignorado. Inclui dano, respawn, checkpoints, poses e derrota dos inimigos,
coleta, HUD, vínculo da música, transições, requisitos da bancada e vitória.
Relatório local em `JacqGame/Logs/Final15.xml`. Exportação com zero erros e
zero avisos no resumo de build, registrada em `JacqGame/Logs/Export15.log`.

A auditoria dos GUIDs não encontrou duplicatas. Sete referências antigas em
Renderer2D.asset não foram localizadas no cache atual da URP. Seis pertencem
a campos de depuração obsoletos e a sétima a m_FallOffLookup, ausente no
código de runtime do pacote. Não houve indicação de falha de carregamento
dessas referências na campanha. A configuração de renderização foi preservada.

A pasta `00-Build-Windows/` inclui o executável, dependências do player e
LEIA-ME.txt. O ZIP `JacqGame-Windows-x64.zip` contém somente essa pasta.
Validação CRC e comparação SHA-256 dos 199 arquivos após extração concluídas.
O ZIP de reserva de 13/12 foi preservado sem alterações. Os ZIPs locais,
cópias de teste, relatórios de execução, caches e saídas intermediárias ficam
fora da publicação pelo .gitignore. Publicar a pasta da versão Windows junto
com o projeto Unity e os documentos da raiz.

O executável inclui um verificador de percurso, adicionado na cópia de
exportação e ativo apenas com `-batchmode -jacqCheckBackup`. O teste chama
o botão inicial e simula movimento, saltos e E pelo Input System, com passos
de tempo fixos. A execução normal não ativa esse verificador.

Teste fora do Editor com o executável extraído do ZIP. O menu iniciou a partida,
Maomao → Jinshi → Maomao completaram 24 coletas por fase e a bancada indicou
a tecla E. O teste confirmou o frasco e o texto de vitória com 72 itens,
7.400 pontos e duas vidas. Saída 0. Registro local em
`JacqGame/Builds/CheckFinal15/Player.log`. Houve um aviso de descarte de
ComputeBuffer ao sair, sem interrupção da campanha. O teste sem interface
não avalia renderização, cliques físicos, áudio ouvido ou execução em outro PC.

## Artes e animação simples dos inimigos (15/12/2026)

Ficha PNG fornecida pelo usuário (1448×1086). Em `Assets/Sprites/Art/Enemies/`
ficaram os oito recortes RGBA em resolução original, sem títulos, molduras
ou sinais de interrogação. A máscara preserva o interior claro das silhuetas.
Importação Sprite Single, Point, sem compressão e sem mipmaps.

| Inimigo | Poses e dimensões em pixels | Pivô | PPU |
| --- | --- | --- | --- |
| Javali | BoarIdle 226×154, BoarWalk 234×154, BoarDefeated 237×120 | centro inferior | 164 |
| Cão imperial | ImperialDogIdle 197×169, ImperialDogRun 245×155, ImperialDogDefeated 256×98 | centro inferior | 164 |
| Corvo | RavenFly 214×165, RavenDefeated 241×79 | centro | 190 |

Nos seis prefabs o filho Enemy Art compensa a escala do corpo para manter
escala mundial 1×1. A arte terrestre parte da base do collider e o corvo
fica centrado. A silhueta pode ultrapassar a caixa nas extremidades, sobretudo
na corrida. Os limites de contato e pisão continuam os originais.

EnemyVisual2D lê o deslocamento horizontal para orientar e trocar as poses,
com oscilação vertical em passos de pixel. Após o pisão, o evento Defeated
mostra a pose final por 0,6 s de jogo com o collider já desligado. Sem novos
clips ou mudanças no Animator. Os utilitários de Editor foram adaptados à
arte filha sem regenerar cenas. Não executar os geradores para jogar.

Fases 1/2/3 em ordem de javalis, cães e corvos: 8/0/0, 1/6/3 e 0/7/3.
Na Sandbox, o estático e a patrulha são javalis e o perseguidor é um cão.
Não há patrulha aérea nessa cena. Conferir visualmente contornos, proporções,
direção, contato nas extremidades e a duração da derrota. O ZIP de 13/12
continua sendo o backup anterior e não inclui estas artes.

Validação em cópia isolada da Unity 6000.5.8f1, Play Mode sem interface.
CampaignTests, CampaignEnemyTests e CombatTests passaram 21/21 em 26,86 s,
mais 1/1 de CameraBoundsAndPatrolStayInConfiguredArea na Sandbox em 1,26 s.
Relatórios locais em JacqGame/Logs/Enemy15.xml e Enemy15Sandbox.xml.
As verificações cobrem distribuição, movimento, limites, dano, pisão,
poses derrotadas dos três tipos, pontuação e fluxo de campanha. A primeira
importação registrou caminhos não encontrados para dois estilos .uss de
com.unity.2d.tooling na cópia. Os oito PNGs foram importados. Comparação
com a cópia anterior confirmou cenas, colliders, Rigidbody2D, Animator
e componentes de comportamento inalterados.

## Raízes e preparo do antídoto na fase 3 (13/12/2026)

Em `PalaceReturn.unity`, as 24 coletas alternam Root01 a Root04 pela posição X,
seis de cada. Cada raiz rende 100 pontos. Valem apenas os 20 ingredientes
da fase atual para liberar o preparo. Mantidos os prefabs, eventos, colliders
e a lógica de consumo. O HUD da fase 3 indica RAÍZES e orienta até a bancada.

A ficha enviada forneceu os seis PNGs de `Assets/Sprites/Art/Phase03Roots/`.
Recorte com limiar de alfa 160, vizinho mais próximo e importação Sprite Single,
Point, sem compressão ou mipmaps. Raízes de 64×64 px, escala X do filho visual
igual à Y e PPU ajustado à área visível para cerca de 0,70 unidade de altura.
Bancada de 192×104 px e frasco de 64×80 px. O panorama da ficha foi excluído.

Jinshi usa Jinshi_Idle em X=386, antes do checkpoint central, sem collider.
A até 4 unidades, informa que trouxe as flores. A bancada fica na saída
(X≈785,65). LevelFlowController recebe as referências jinshi, bench e antidote
somente nessa cena. Com bancada, o gatilho automático deixa de concluir a fase.
A até 2,2 unidades, SessionUI informa quantas raízes faltam ou pede E.
Ao pressionar E em jogo com a meta atingida, a tela existente mostra o frasco
e informa que Maomao e Jinshi salvaram a pessoa envenenada. O percurso
automatizado de campanha também envia E na bancada.

As cenas salvas dispensam configuração manual. Recriar a campanha pelo gerador
pode sobrescrever os ajustes. Conferir em jogo a leitura das mensagens,
a escala dos recortes, o enquadramento da bancada e o painel de vitória.

Validação em 13/12 na Unity 6000.5.8f1, em cópia isolada, batchmode e nographics.
A primeira tentativa foi interrompida por falha de licença na sandbox.
Na segunda cópia, oito arquivos de interface de pacotes do Editor tiveram
erros de caminho na importação inicial. A primeira rodada concluiu 5/7 testes.
Ajustado o roteamento do teclado simulado em batchmode numa cópia temporária
de InputSettings, restaurada após cada teste. Resultado final de CampaignTests
em Play Mode: 7/7 aprovados, 0 ignorados, 12,35 s. Relatório local em
`JacqGame/Logs/FinaleCheck02/Repeat.xml`. Cobertura de 19 raízes, E fora
da bancada, ausência de vitória automática, preparo com 20, frasco, texto,
NPC, distribuição e pontuação. Sem nova build ou validação visual.

## Flores raras da fase 2 (13/12/2026)

Em `OutsideExploration.unity`, Jinshi coleta os ingredientes do antídoto de
Maomao. Os 24 coletáveis alternam flores brancas, azuis, roxas e vermelhas
da esquerda para a direita, seis por cor. Os PNGs `Flower01.png` a `Flower04.png`
em `JacqGame/Assets/Sprites/Art/Phase02Flowers/` foram recortados da imagem
fornecida (2172×724), com limiar de alfa 160 e redução por vizinho mais próximo.
Cada imagem RGBA tem 64×64 px. As áreas visíveis medem respectivamente
47×60, 54×60, 50×60 e 59×60 px. Sprite Single, Point, sem mipmaps ou compressão,
56,47059 pixels por unidade e escala uniforme no filho visual mantêm cerca
de 0,70 unidade de altura visível, como nas ervas da primeira fase.

Somente sprite e escala X do filho visual mudaram em 20 instâncias de prefab
e quatro objetos locais. Permanecem 100 pontos por ingrediente e meta de 18.
O HUD compartilhado ainda exibe ERVAS. Regerar a campanha pode perder os ajustes.

Validação estática concluída para dimensões, transparência, ausência de
fragmentos isolados, GUIDs e seis referências por flor. A reversão em memória
dos ajustes reproduziu o SHA-256 original da cena. Os outros 303 arquivos
anteriores em Assets permaneceram idênticos. Sem execução da Unity ou build.
Após a importação automática, conferir visualmente a escala e a coleta em jogo.

## Ervas medicinais da fase 1 (13/12/2026)

Os quatro PNGs enviados para o projeto foram preservados em
`JacqGame/Assets/Sprites/Art/Phase01Herbs/Herb01.png` a `Herb04.png`, na ordem
dos anexos. Sprite Single com transparência, pivô central, filtro bilinear,
sem mipmaps ou compressão. Os valores de 748, 881, 876 e 898 pixels por unidade
compensam as margens transparentes para obter cerca de 0,70 unidade de altura
visível. A escala X do filho Village Visual acompanha Y para evitar distorção.

Em `PalaceInvestigation.unity`, as 24 ervas alternam 01–04 da esquerda para
a direita, seis de cada. Apenas sprite e escala visual mudaram em 20 instâncias
de prefab e quatro objetos locais. Permanecem 100 pontos e um item por erva,
meta de 16, mesmos colliders, consumo e HUD. Prefabs e demais fases preservados.
A distribuição está salva na cena. Recriar a campanha pelo gerador pode
substituir essas personalizações.

Validação estática de PNGs, GUIDs e referências concluída. A reversão em memória
dos ajustes visuais reproduziu o SHA-256 da cena anterior. Sem execução da Unity.
Após a importação automática, conferir proporções, coleta e HUD em Play Mode.

## Campanha ampliada para percursos de 2–3 minutos (12/12/2026)

Esta seção substitui os comprimentos e a distribuição das fases nas seções
anteriores. AGENTS.md, REQUIREMENTS.md e o estado atual foram consultados;
branch `luan` confirmada por leitura de `.git/HEAD`, sem operações Git.

### Estrutura e parâmetros mantidos

As três cenas continuam Maomao → Jinshi → Maomao, com vitória somente na terceira.
Mantidos motor, Rigidbody2D/collider, escala visual 1,1875, velocidades de andar
5 e correr 8, pulo, energia, dano, invulnerabilidade, cura, checkpoints, áudio,
objetivos e transições. A extensão é composição de cena por Editor, sem uma
nova lógica de gameplay ou redução artificial da velocidade.

| Fase | Distância início→saída | Início X | Checkpoints X (25% / 50% / 75%) | Saída X | Objetivo |
| --- | --- | --- | --- | --- | --- |
| PalaceInvestigation | 737,39 | −5,50 | 178,85 / 363,19 / 547,54 | 731,89 | 16 ervas |
| OutsideExploration | 751,60 | −7,70 | 180,20 / 368,10 / 556,00 | 743,90 | 18 ervas |
| PalaceReturn | 791,15 | −5,50 | 192,29 / 390,07 / 587,86 | 785,65 | 20 ervas |

Spawn Y=0,72; chão Y=0; checkpoints Y=0,6 com Spawn Offset existente (0;1),
portanto respawn Y=1,6; saída Y=1. Os colliders do chão foram estendidos até
3 unidades após a saída, e a zona de queda acompanha a nova largura.
Os demais trechos antigos do chão foram desabilitados para evitar sobreposição.
Não foram criados buracos incompatíveis com a grama contínua dos backgrounds.

Cada fase tem quatro blocos: início, exploração, desafio e aproximação final.
Hierarchy `Extended Route` contém os novos objetos agrupados nesses quatro
trechos; instâncias originais reutilizadas mantêm os grupos e referências
anteriores. Há seis ervas por bloco, total **24 por fase**, espaçadas pelo
percurso; duas por bloco ficam sobre plataformas baixas. Os objetivos deixam
margem para itens opcionais e usam o mesmo contador/HUD e bloqueio da saída.

Plataformas de madeira e apoios superiores opcionais aparecem regularmente;
o terceiro bloco tem um apoio adicional e a escada existente como desvio.
Dois encontros de patrulha por bloco, reutilizando os comportamentos existentes;
fases 2/3 também possuem patrulhas aéreas. Chocolates após o primeiro encontro
e na plataforma antes da última patrulha de cada bloco, um frasco
por bloco e perigos distribuídos substituem a concentração anterior no começo.
Há **11 chocolates por fase**: oito nos encontros/plataformas e três próximos
aos checkpoints. Recuperam uma vida até o máximo existente de três; não há
cura automática ao ativar checkpoint nem alteração da lógica de dano.
Os eventos de coleta/derrota foram religados ao GameAudio da cena.

### Backgrounds e câmera

Os PNGs originais e as importações não foram editados. Novos assets Sprite em
`Assets/Settings/Campaign/BackgroundSegments/` apontam para retângulos das
texturas existentes: vila com faixa inicial de 435 pixels, miolo de 1280 e
faixa final de 457; jardim com faixas de 400/1372/400, todos com altura 724.
A proporção e a escala originais são mantidas:
vila 2,1; jardim 2,1546962. O miolo alterna orientação normal/espelhada para
emendar bordas iguais; início e final são mantidos sem espelhar. No jardim,
isso mantém os dois portões apenas nas extremidades e repete o bosque central.

São 27 segmentos centrais na fase 1, 25 na fase 2 e 29 na fase 3. Os sprites originais
dos objetos Background foram ocultados e receberam filhos em `Extended Background`.
Sorting Default/−1000, Z=5, alinhamento do caminho Y=0 e Orthographic Size 6,5
preservados. Limites horizontais acompanham o novo conjunto, com margem interna
de 0,05; limites verticais e offset de cada fase permanecem anteriores.

Limitações: os miolos repetem elementos reconhecíveis e as emendas espelhadas
podem produzir simetria perceptível. Trata-se de cenário provisório construído
com a arte disponível, sem parallax, novas imagens ou esticamento horizontal.
As pontes, cascatas e degraus continuam decorativos; o piso físico é plano.
Ainda será necessária arte modular específica para eliminar a repetição e
ajustar o relevo definitivo. A Sandbox original permanece independente.

### Ferramentas e validação

**JacqGame > Campaign > Extend Three Levels** recompõe as três fases existentes,
preservando os GUIDs das cenas e fontes. É reaplicável e restaura esta distribuição;
salve personalizações antes de usá-lo. `Create or Update Three Levels` também
aplica a extensão, e `Apply Phase 2 Panorama` mantém a extensão quando presente.
Nenhum desses comandos precisa ser executado para jogar as cenas já salvas.

**Start Timed Campaign Walkthrough** joga a sequência por input real simulado
de A/D/Espaço, sem teleporte, pontos forçados ou vidas extras, a Time.timeScale=1.
Pausa no começo de cada fase para inspeção na aba Game; retome pelo
Pause do Editor. As mudanças de bloco são registradas sem interromper o movimento.
Cronometragem usa tempo de jogo e exclui as pausas de inspeção, iniciando
na composição da fase e encerrando no evento real de conclusão. Registro:
`JacqGame/Logs/ExtendedCampaignTiming.txt`. O percurso coleta as 24 ervas e anda
na velocidade normal, incluindo pulos, quedas sobre plataformas e eventuais danos.

**Passagem completa final em Game / Play Mode / 1920×1080:**

| Fase | Tempo de jogo medido | Arredondado |
| --- | --- | --- |
| PalaceInvestigation | 150,67 s | 2min31s |
| OutsideExploration | 152,25 s | 2min32s |
| PalaceReturn | 161,17 s | 2min41s |

Sequência completa concluída sem Game Over, com 72 ervas, 7.600 pontos e duas
vidas ao final; vitória somente na terceira saída. Foram exercitados pulos,
plataformas, danos, curas, pisões, três checkpoints por fase e transições
Maomao/Jinshi/Maomao. `VerifyViewport` acompanhou o retângulo conjunto dos
segmentos durante o percurso, sem bordas externas visíveis. Repetição/simetria
da arte e água com piso físico plano continuam como limitações conhecidas.

É uma referência de travessia por controles simulados, andando e coletando
todas as ervas, sem sprint, sem teleporte e sem esperas intencionais. As pausas
de inspeção do Editor foram excluídas; não foi acelerado Time.timeScale.
Jogadores que correm/pulam itens podem terminar antes; exploração ou retornos
após dano podem alongar a duração. Não foi realizado estudo com jogadores humanos.
Resultados em `Logs/ExtendedCampaignTiming.txt` e `ExtendedCampaignDurations.json`.

Suíte Play Mode final executada na Unity 6000.5.8f1 em 12/12/2026,
**16:10:01–16:10:37 (UTC−3): 39/39 aprovados, 0 falhas/ignorados**, 35,60 s.
Relatório `Logs/SandboxPlayModeResults.xml`. Os 38 testes anteriores foram
executados; o teste adicional verifica extensão, chão contínuo, seis ervas por
bloco, três checkpoints, distribuição dos inimigos, velocidades 5/8 e recuperação
alcançável (11 chocolates, incluindo checkpoint e plataforma anterior à patrulha).
Os testes de campanha agora consultam os objetivos configurados, em vez de
exigir os antigos 3/4/5 itens.

Auditoria SHA-256 ao final: Sandbox, PNGs originais e poses, .meta anteriores,
prefabs, CharacterDefinitions, scripts de runtime, Packages e ProjectSettings
preservados em relação ao início desta etapa. Mudanças limitadas às três cenas,
seus objetivos e ferramentas/testes de Editor descritos abaixo. Nenhuma operação Git.

Na validação intermediária houve Game Over perto da saída da terceira fase.
Revisada a distribuição dos chocolates: o segundo de cada bloco passou à
plataforma baixa anterior à última patrulha, e cada checkpoint recebeu um
chocolate a cinco unidades à frente. O teste de layout verifica essa recuperação
alcançável. Registro anterior preservado em
`Logs/ExtendedCampaignTimingBeforeRecovery.txt`; os tempos finais acima foram
medidos na nova passagem completa, sem aumentar vidas ou forçar invulnerabilidade.

Também foi corrigida uma ponta de telhado destacada nas primeiras emendas da
vila: os recortes finais excluem as extremidades da copa e do beiral, preservando
os pixels do arquivo de origem. A medição final usou esses recortes corrigidos.

Arquivos desta etapa: três cenas em `Assets/Scenes/Campaign`, os objetivos
`Settings/Campaign/Level01/02/03.asset`, seis novos Sprites de recorte e seus
.meta, novo `Scripts/Editor/CampaignLengthBuilder.cs`, ajustes em
`CampaignBuilder`, `PhaseTwoBackgroundBuilder`, `SandboxPresentationWalkthrough`
e `Tests/PlayMode/CampaignTests.cs`. Os scripts de runtime do jogo não foram
reescritos. Não foram alteradas dependências nem gerada nova build nesta etapa;
o executável anterior ainda contém os percursos curtos.


## Panorâmica do caminho entre palácios — somente fase 2 (12/12/2026)

Esta seção atualiza o background e os pontos de início/saída da segunda fase.
Lidos AGENTS.md, REQUIREMENTS.md e o estado da campanha antes da edição;
branch `luan` conferida por leitura de `.git/HEAD`, sem operações Git.

### Imagem, importação e Hierarchy

- Fonte local nova: `Assets/Sprites/Art/Jardim Imperial entre Cerejeiras e Montanhas.png`,
  **2172×724 (3:1)**. O PNG original foi preservado.
- Importação Sprite (2D and UI), Single, Point, Compression None, PPU 100,
  Full Rect, pivot central, sem mipmaps, NPOT None, Clamp, tamanho máximo 4096
  para preservar os 2172 pixels de largura na importação.
- Substituído o sprite apenas em `Assets/Scenes/Campaign/OutsideExploration.unity`.
  Hierarchy: **Environment / Background / Background_ImperialGarden**
  (o objeto `Background_Village` da fase 2 foi reutilizado e renomeado).
  Sorting Layer `Default`, Order **−1000**, Z=5, atrás de toda a gameplay.
- Escala proporcional **(2,1546962; 2,1546962; 1)**, posição
  **(13; 3,8138125; 5)**. Dimensões no mundo **46,8×15,6**.
  A superfície do caminho, aproximadamente na linha 539 a partir do topo,
  foi alinhada ao chão físico existente em **Y=0**. Não há recorte, repetição,
  parallax nem distorção da proporção.

### Câmera, começo e fim

- Orthographic Size mantido em **6,5**; tamanho visual do Jinshi **1,1875**
  e seu offset dos pés não foram alterados.
- Offset do acompanhamento na fase 2: **(2; 4,2; −10)**, antes (2; 4,8; −10).
  Limites iguais no `CameraFollow2D` e no `LevelFlowController`:
  **X −10,35..36,35; Y −3,936188..11,563812**. Margem interna de 0,05 unidade
  em relação à arte evita revelar a borda externa durante o movimento suave.
  Em 16:9, o centro da câmera fica limitado a aproximadamente
  **X 1,20556..24,79444; Y 2,56381..5,06381**.
- `Initial Spawn` e posição inicial da instância do jogador: de
  **(−5,5; 0,72)** para **(−7,7; 0,72)**, junto ao portão esquerdo.
- `Sandbox Systems / Level Exit`: de **(33; 1)** para **(34,4; 1,1)**,
  alinhado à aproximação do portão direito e ainda sobre o chão que termina
  em X=35. Collider/trigger, escala e componente de progressão preservados.
  Ocultado somente o Sprite Renderer branco provisório da saída para não
  cobrir a porta pintada. Não foi implementada interação por porta ou fade.
- Inimigos, cinco ervas, chocolates, frascos, checkpoint, plataformas, escada,
  perigos e colliders do terreno mantêm a distribuição anterior. Objetivo de
  **4 ervas**, danos, energia, controles e sequência da campanha permanecem iguais.
  Nenhum prefab de gameplay ou configuração compartilhada de personagem mudou.

### Ferramentas e execução

`PhaseTwoBackgroundBuilder` adiciona **JacqGame > Campaign > Apply Phase 2 Panorama**,
que abre/salva somente a segunda fase e reaplica as configurações acima. Não
executar o gerador das três fases para aplicar esta mudança; as cenas finais
já estão salvas e não exigem configuração manual adicional.

Para jogar a campanha, usar **Open First Level**, Play e Iniciar nova partida;
a nova panorâmica aparece ao avançar para Jinshi. Para inspeção direta, usar
**Start Phase 2 Walkthrough** em Game / Full HD (1920×1080). A ferramenta inicia
uma sessão local na fase 2, usa os controles/pickups reais e pausa no início,
após 2/3/5 ervas e antes da saída. Retomar pelo botão Pause do Editor. Ao chegar
à terceira cena, ela encerra a condução e pausa, sem jogar ou salvar a fase 3.
O percurso geral da campanha também reconhece o novo nome do background e
consulta a posição real da saída, evitando coordenadas fixas antigas.

`CampaignTests` passou a consultar os Transforms reais da saída/spawn para que
o teste verifique a composição salva, em vez de exigir X=33/−5,5 em todas as fases.

### Validação e limitações

- Suíte Play Mode executada novamente na Unity 6000.5.8f1 em 12/12/2026,
  **12:05:58–12:06:33 (UTC−3): 38/38 aprovados, 0 falhas/ignorados**, 34,57 s.
  Relatório `JacqGame/Logs/SandboxPlayModeResults.xml`. Sem novos testes para
  parâmetros puramente visuais; adaptados os testes existentes da campanha
  para consultar saída/spawn reais. Preservada a cobertura de vida, dano,
  energia, objetivos, poses, inimigos, respawn, restart e sequência completa.
- **Game / Play Mode / Full HD 1920×1080:** percurso físico por input simulado,
  do portão esquerdo ao direito, cinco ervas coletadas (objetivo mínimo 4),
  checkpoint ativado, 500 pontos e transição normal para PalaceReturn/Maomao,
  sem vitória antecipada. Sem teleporte, pontuação forçada ou vidas extras.
  Conferidos início, bosque, cascata e aproximação do portão final.
  `VerifyViewport` acompanhou as bordas da câmera contra o retângulo da arte
  durante todo o percurso, sem revelar áreas externas.
  Registro `JacqGame/Logs/PhaseTwoPanoramaWalkthrough.txt`.
- Auditoria SHA-256 contra o início desta sessão: fases 1/3, Sandbox,
  configuração/prefab/poses do Jinshi, imagens originais, .meta anteriores e
  dependências preservados. O diff da fase 2 contém somente background,
  configuração da câmera, spawn/posição inicial do jogador e saída/renderizador.
- Não foi gerada nova build, conforme solicitado. Nenhuma operação Git.

Arquivos intencionais: `OutsideExploration.unity`, novo
`Scripts/Editor/PhaseTwoBackgroundBuilder.cs` e seu .meta,
`Scripts/Editor/SandboxPresentationWalkthrough.cs`,
`Tests/PlayMode/CampaignTests.cs`, novo .meta da panorâmica e este documento.
A Unity também reserializou `ProjectSettings/ProjectSettings.asset` durante
as operações do Editor/Play Mode; não foi editado manualmente. Não foi feita
restauração especulativa de campos globais ou atualização de dependências.

A arte tem degraus nos portões e uma ponte arqueada sobre a cascata. São
decorações do background; o trajeto físico continua plano e sólido em Y=0.
Na faixa da água, o personagem pode parecer atravessar a frente da ponte sobre
um piso invisível. Não foram criadas rampas, buracos, colisões para a ponte ou
oclusão de foreground, respeitando o escopo de apresentação. A linha da grama
também varia alguns pixels ao longo da ilustração, logo o alinhamento é uma
aproximação uniforme. O enquadramento foi priorizado para 16:9; outros aspectos
não foram validados nesta entrega.


## Campanha de três fases e Jinshi (12/12/2026)

Esta seção é o estado mais recente e autoriza as três fases solicitadas,
substituindo o planejamento antigo que adiava a criação delas. Lidos AGENTS.md,
REQUIREMENTS.md e DEVELOPMENT.md. Branch `luan` conferida por leitura de
`.git/HEAD`, sem comandos ou operações Git.

### Personagens e extração

- Ficha encontrada: `Assets/Sprites/Art/WhatsApp Image 2026-12-08 at 22.30.46.jpeg`
  (1536×1024). Extraídas Idle, Walk, Run, Jump e Hurt para
  `Assets/Sprites/Art/JinshiPlayerPoses/Jinshi_<pose>.png`.
- Reutilizada a rotina de `PlayerPoseBuilder`, agora parametrizada por pasta e
  prefixo. Recorte dos pixels da ficha, remoção do fundo exterior e sombra,
  descarte de elementos desconectados; não houve geração/redesenho de poses.
  Todos os PNGs têm 256×256, alpha transparente, pés na linha 16, pivot dos pés,
  PPU 128, Sprite Single, Point, Compression None e sem mipmaps.
- `CharacterDefinition` guarda nome, controller, sprite inicial, escala visual e
  deslocamento dos pés. `CharacterAppearance` aplica a configuração na composição
  da cena. Não há comando de troca durante a partida.
- Assets `Settings/Campaign/Maomao.asset` e `Jinshi.asset`. Ambos mantêm escala
  visual 1,1875 e offset (0; -0,7; 0). Rigidbody2D, collider 0,8×1,4, motor,
  vida, energia, input e presenter são compartilhados, sem copiar a lógica.
- `Jinshi.overrideController` reaproveita `SandboxPlayer.controller`, substituindo
  somente os cinco clips pelas poses estáticas de `Animations/JinshiPlayerPoses`.
  Hurt, flipX, corrida e pulo usam os parâmetros e eventos existentes.

### Fases, objetivos e progressão

| Cena em Assets/Scenes/Campaign | Personagem | Ervas necessárias | Inimigos provisórios |
| --- | --- | --- | --- |
| PalaceInvestigation.unity | Maomao | 3 | Terrestre lento |
| OutsideExploration.unity | Jinshi | 4 | Lento, rápido e aéreo |
| PalaceReturn.unity | Maomao | 5 | Dois rápidos e um aéreo |

Cada cena foi copiada da Sandbox e recebeu distribuição própria de plataformas,
ervas e inimigos. Há cinco ervas alcançáveis em cada fase; as excedentes dão
pontos normalmente. Todos os backgrounds usam a vila existente como placeholder:
os nomes indicam a função das fases, sem novo enredo, diálogo ou arte definitiva.
Câmera 6,5, limites, background 2,1, chão sólido, colliders, checkpoints,
chocolates, frascos, escada, perigos e saída foram reaproveitados.

`LevelDefinition` configura título, personagem e quantidade necessária no
Inspector. `LevelObjective` observa apenas `GameSession.LevelItems`, portanto
cura, energia e pontos de inimigos não satisfazem a coleta. O HUD mostra fase,
personagem e `ERVAS atual/necessárias`, mudando a instrução ao liberar a saída.
`LevelExit2D` só avança após o objetivo; permanecer dentro do trigger também
permite avançar quando a última coleta acontece ali.

`LevelFlowController` contém a sequência de três caminhos. A pontuação e as vidas
seguem entre fases, o objetivo e o checkpoint reiniciam por cena, e a energia
começa cheia. Restart mantém vidas e pontos já consolidados das fases anteriores,
descartando os itens/pontos temporários da fase atual. Menu/nova partida voltam
à primeira fase. Vitória ocorre somente na saída da terceira fase. A Sandbox
continua com sua sequência técnica independente de uma cena.

### Inimigos reutilizáveis

Novos prefabs `SlowGroundEnemy`, `FastGroundEnemy` e `AirPatrolEnemy`, em
`Assets/Prefabs`. As variantes terrestres reutilizam `PatrolEnemy2D` e
`EnemyGroundMovement2D`, incluindo detecção existente de parede/borda. Adicionada
opção de intervalo relativo ao spawn, evitando editar coordenadas absolutas ao
reposicionar uma instância. A distância representa o percurso total, centrado
na posição inicial. Aéreo usa `AirPatrolEnemy2D`, patrulha entre extremos em um
eixo configurável, sem precisar de chão. Todos usam `EnemyContact2D`, stomp,
pontuação, invulnerabilidade, knockback e eventos de áudio existentes.

| Prefab | Speed | Patrol Distance | Contact Damage |
| --- | --- | --- | --- |
| SlowGroundEnemy | 1,2 | 4 | 1 |
| FastGroundEnemy | 3,2 | 5 | 1 |
| AirPatrolEnemy | 2 | 4 | 1 |

Velocidade/distância ficam no componente de patrulha; dano, possibilidade de
stomp, impulso e pontos no `EnemyContact2D`. Dano configurável passa pela mesma
proteção de invulnerabilidade e desconta o valor uma única vez por impacto.
Corpos roxo/coral/ciano continuam geométricos provisórios, sem armas/ataques.

### Automação e execução manual

1. Abrir `JacqGame` na Unity 6000.5.8f1, aguardar importação/compilação.
2. **JacqGame > Campaign > Open First Level**, selecionar a aba Game em
   **Full HD (1920×1080)**, Play e **Iniciar nova partida**.
3. A/D ou setas movem, Shift corre, Espaço pula, W/S escala e ESC pausa.
   Coletar pelo menos 3 ervas e chegar à saída à direita (X≈33).
4. Conferir Jinshi, objetivo 0/4 e pontos/vidas mantidos na segunda fase.
   Coletar 4 e sair; conferir Maomao e objetivo 0/5 na terceira.
5. Coletar 5 e sair: somente agora aparece Vitória. Testar Menu inicial/nova
   partida e Reiniciar fase no menu de pausa.
6. Ajustes futuros: editar os assets `Level01/02/03` em `Settings/Campaign`,
   os assets de personagem e as instâncias/prefabs de inimigos pelo Inspector.
   Não é necessária configuração manual adicional para jogar as cenas salvas.

**Create or Update Three Levels** recompõe as três cenas e os assets, reextraindo
Jinshi; restaura os layouts de referência e pode sobrescrever personalizações
nessas cenas. A Sandbox original não é salva/modificada por esse gerador.
**Start Campaign Walkthrough** percorre por input simulado, sem teleporte,
pontos forçados ou vidas extras, pausando no início, após 2 e após 5 ervas de
cada fase. Retomar pelo botão Pause do Editor em cada inspeção; parar Play no fim.
O menu de build da campanha usa as três cenas, seguidas pela Sandbox para testes.

### Validação desta entrega

- Suíte Play Mode final executada na Unity 6000.5.8f1 em 12/12/2026,
  11:16:35–11:17:09 (UTC−3): **38/38 aprovados, 0 falhas/ignorados**, 34,42 s.
  Relatório: `JacqGame/Logs/SandboxPlayModeResults.xml`. Os 30 testes anteriores
  passaram; oito novos cobrem sequência completa, bloqueio da saída, objetivo
  e HUD, restart/menu/contabilidade, Jinshi com cinco poses e energia/física,
  PNGs uniformes/alpha/pés, velocidades/limites terrestres, patrulha aérea e
  stomp, dano configurável com proteção contra repetição.
- Execuções intermediárias: 34/38, depois 37/38. Falhas detectaram referências
  de configuração perdidas ao abrir cenas no gerador; corrigido persistindo os
  assets antes da abertura e recarregando as referências. A suíte final acima
  foi executada depois da correção e da revisão dos layouts.
- **Aba Game em Play Mode / 1920×1080:** percurso completo das três fases por
  A/D/Espaço simulados, sem teleporte, pontuação forçada ou vidas extras.
  Conferidos Maomao/Jinshi/Maomao, progresso 3/4/5, checkpoints, plataformas,
  dano com perda de coração/piscar, recuperação por chocolate e transições.
  Coletadas todas as 15 ervas; vitória na terceira saída com 1.500 pontos e
  duas vidas. Os limites da câmera permaneceram dentro da arte em todo o
  percurso. Registro: `JacqGame/Logs/CampaignWalkthrough.txt`.
- No primeiro percurso uma erva sob uma plataforma deixou a automação esperando
  sobre ela; redistribuídas as ervas fora da projeção das plataformas nas novas
  fases e repetido o percurso completo. A Sandbox não foi alterada.
- Corrida, consumo de energia, pulo e Hurt do Jinshi foram exercitados pelo
  teste com input real no Play Mode. O percurso visual caminhou/pulou; não foi
  usado para afirmar cobertura visual de exaustão de energia.
- **Build Windows x64 Development executado:** `Succeeded; errors=0; warnings=0`.
  Saída `JacqGame/Builds/Campaign/JacqGame.exe`, relatório
  `JacqGame/Logs/CampaignBuildResult.txt`. Inclui as três fases em ordem e a
  Sandbox depois delas; a Sandbox não faz parte da sequência da campanha.
  O executável foi compilado, mas não foi percorrido separadamente nesta entrega;
  a validação visual completa ocorreu no Editor em Play Mode.
- Auditoria SHA-256 contra o estado inicial desta sessão: **Sandbox original
  idêntica byte a byte; nenhum .meta preexistente ou imagem anterior alterado**.
  Prefab original do player, controller/clips da Maomao, configurações globais
  de câmera/renderização e Packages preservados. Ao final, apenas
  `EditorBuildSettings.asset` mudou em ProjectSettings; alterações temporárias
  do Test Runner em PlayerSettings não permaneceram após o build.
- Divergência URP anteriormente investigada permanece: manifest 17.6.0 e lock
  17.5.0. Nenhuma dependência foi atualizada; não houve erro/aviso no build atual.

### Arquivos e preservação

Novos scripts: `CharacterDefinition`, `CharacterAppearance`, `LevelDefinition`,
`LevelObjective`, `AirPatrolEnemy2D`, `CampaignBuilder`; novos testes:
`CampaignTests`, `CampaignEnemyTests`. Novos assets: três cenas de campanha,
cinco PNGs Jinshi, cinco clips, dois CharacterDefinitions, três LevelDefinitions,
um AnimatorOverrideController e três prefabs de inimigos, com novos .meta.

Scripts existentes ajustados: `GameSession`, `PlayerLifeController`,
`EnemyContact2D`, `PatrolEnemy2D`, `LevelFlowController`, `LevelExit2D`,
`HUDPresenter`, `SessionUI`, `PlayerPoseBuilder`, `SandboxPresentationWalkthrough`.
`EditorBuildSettings.asset` passa a listar a campanha primeiro e a Sandbox depois.
Documentação atualizada neste arquivo e em `ART_SOURCES.md`.

Sem dependências novas, parallax, troca em gameplay, inventário, alquimia ou
diálogos. Os cenários continuam placeholders e as poses têm um frame cada.


## Sandbox integrada: vila, energia e coletáveis (12/12/2026)

Esta seção substitui as pendências anteriores sobre escala visual e buraco X=9..12.
Lidos AGENTS.md, REQUIREMENTS.md e este planejamento antes da implementação.
Branch `luan` confirmada lendo `.git/HEAD`; **nenhuma operação Git executada**.

### Resultado e parâmetros

- A escala visual **1,1875** já estava aplicada ao filho `Character Visual`
  (25% acima de 0,95); foi mantida sem novo aumento cumulativo. Posição local
  (0; -0,7; 0), pivot dos pés, cinco poses e flipX preservados. O menu de
  extração de poses agora também mantém essa escala ao reaplicar.
- Rigidbody2D, CapsuleCollider2D, root transform, velocidades 5/8, impulso 12 e
  gravidade 3 permaneceram iguais. A hitbox 0,8×1,4 cobre o tronco; cabelo,
  laços e laterais da roupa podem excedê-la visualmente. Os pés da hitbox e da
  arte continuam na mesma base; não foi aumentada a física para incluir adornos.
- Adicionado `Test Geometry/Village Solid Ground`, collider em (10,5; -0,5),
  tamanho (3,02; 1), topo Y=0 e material do chão existente. A pequena sobreposição
  lateral evita frestas. **X=9..12 agora é chão sólido**, coerente com a grama.
  A zona de queda continua existindo como proteção fora do percurso.
- As três plataformas de teste mantêm posição, tamanho e colliders; somente
  seus renderers cinzas foram ocultos e substituídos por filhos com madeira
  bordô/dourada. Câmera 6,5, seus limites e background (escala 2,1 e posição
  13; 5,292; 5) preservados.
- **Ervas** substituem os itens de pontos: cada uma mantém 100 pontos/1 item.
  **Chocolate** substitui as duas curas: +1 vida, máximo 3, sem pontos/itens.
  **Frasco fictício**: +40 energia, sem pontos/itens. Dois exemplos em X=5,5
  e X=20,5, Y=0,65. Cura/energia cheias não desperdiçam o respectivo item;
  OnTriggerStay permite coletá-lo depois de perder o recurso ainda em contato.
- Prefabs reutilizáveis novos: `HerbCollectible`, `ChocolateCollectible` e
  `EnergyVialCollectible`. Os prefabs antigos de coleta e cura também receberam
  os visuais novos, preservando GUIDs e instâncias já usadas na cena/testes.
- Checkpoint existente reutilizado: lanterna oriental em um filho visual, com
  realce ao ativar. SpawnOffset e lógica de respawn mantidos. O root/collider
  do marcador não foi escalado para acompanhar a decoração.
- Novos sprites transparentes em `Assets/Sprites/Art/VillageProps/`: Chocolate,
  Herb, EnergyVial, Lantern e Platform. Skill **imagegen**, ferramenta built-in;
  prompts e origem registrados em `ART_SOURCES.md`. Reduzidos por vizinho mais
  próximo, importados com **Sprite/Single, Point, Compression None, PPU 64,
  sem mipmaps**. Nenhum PNG anterior foi alterado.

### Energia modular

`PlayerEnergy` não conhece nome/personagem, input, sprites, HUD ou sessão.
O motor consulta a disponibilidade de corrida e atualiza o recurso no tempo de
física. Sem o componente, mantém a corrida anterior, permitindo reutilização.

| Campo no Inspector | Padrão | Comportamento |
| --- | --- | --- |
| Maximum | 100 | Capacidade e energia inicial |
| Sprint Cost Per Second | 20 | Consumo durante deslocamento em corrida |
| Recovery Per Second | 8 | Recuperação ao andar, parar ou escalar |
| Resume Sprint At | 20 | Limiar para voltar a correr depois de esgotar |
| Energy Amount no coletável | 40 | Recuperação instantânea do frasco |

Corrida sem energia vira caminhada; pulo e escalada continuam disponíveis.
O limiar evita alternância rápida entre Run/Walk com Shift pressionado. O recurso
é limitado a 0..Maximum, emite Changed para integração e congela com a pausa.
Uma nova cena/partida inicia cheio; respawn dentro da mesma cena mantém o
recurso corrente. A coleta usa os mesmos eventos/feedback/áudio existentes.

### HUD e organização

Mantidos os três corações, pontos e itens. Adicionados barra e valor numérico
de energia no canto superior direito. Os três cartões usam fundo bordô escuro,
contorno dourado, texto creme e energia verde-jade para contraste com céu/nuvens.
Menus e botões receberam as mesmas cores. Layout por âncoras, CanvasScaler
existente de referência 1280×720, validado renderizando em **1920×1080**.

`VillageSandboxBuilder.Apply` / menu **JacqGame > Sandbox > Apply Village Gameplay
Upgrade** compõe a cena de forma aditiva e reaplicável: configura arte/prefabs,
energia, chão, referências de HUD e inscrição dos novos coletáveis no áudio.
Os PNGs finais já existem; nenhuma geração de imagem é necessária para abrir
o projeto ou repetir a configuração. Não foram adicionadas dependências.

### Verificações executadas e limites

- Primeira suíte: **28/29 aprovados**. A única falha esperava sete coletáveis
  fixos; a cena passou a ter nove com os frascos. Corrigido o teste para comparar
  a quantidade restaurada com a quantidade inicial, preservando sua finalidade.
- Suíte final na Unity 6000.5.8f1: **30/30 aprovados, 0 falhas/ignorados**,
  duração 24,10 s, 12/12/2026 às 10:39–10:40 (UTC−3).
  `Logs/SandboxPlayModeResults.xml`. Os 23 testes existentes foram executados;
  adicionados seis testes de energia/cura e um de chão sólido/HUD. Cobertura:
  consumo/recuperação/limites, limiar de exaustão, andar/pular com Shift e energia
  zero, pausa, frasco em cheio/restauração única, chocolate, corações, dano,
  invulnerabilidade, respawn/checkpoint, restart, pontuação, inimigos e vitória.
- **Aba Game / Play Mode / Full HD 1920×1080:** percurso por input real simulado,
  sem teletransportes, vidas extras ou dano forçado. Partida em X=-5,5, inspeções
  em X=-8,20, 7,56, 18,92, 31,42 e vitória em X=32,32. Contato com o inimigo
  reduziu um coração; chocolate restaurou o terceiro; ervas pontuaram; checkpoint
  gravou (7,5; 1,6). Corrida no trecho central consumiu energia, chegando a 78,4
  após a parada; frasco de X=20,5 restaurou até 100 e desapareceu. Vitória:
  **3 vidas, 200 pontos, 2 ervas, 100 energia**, um frasco restante. Outras ervas
  foram ultrapassadas durante o salto; o objetivo não exigia coletar todas.
  Registro: `Logs/SandboxPresentationWalkthrough.txt`. Nenhum viewport escapou
  da imagem. A confirmação de respawn e energia zero foi automatizada em Play
  Mode; não se alega queda natural no antigo buraco, que já é sólido.
- **Build Windows x64 executado e concluído: Succeeded; errors=0; warnings=0.**
  `Builds/Sandbox/JacqGame.exe`, resultado em `Logs/SandboxBuildResult.txt`.
  Executável aberto e interface observada em Full HD. O percurso detalhado
  documentado acima foi feito no Editor, não atribuído ao executável.
- A primeira tentativa de automação batch encerrou antes de compilar (código 1).
  O trabalho foi aplicado e testado pelo Editor aberto pela Unity Hub.
- Conferência por hashes/blocos serializados: `.meta` anteriores, PNGs originais
  e poses, animações/controllers, scripts de inimigos, Rigidbody/collider/root
  do jogador, blocos de câmera/background e dependências foram preservados.
- Durante o build (10:43), a Unity também regravou automaticamente
  `Assets/Settings/DefaultVolumeProfile.asset`,
  `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`,
  `Assets/Settings/UniversalRP.asset` e `ProjectSettings/ProjectSettings.asset`.
  Seus hashes diferem da linha de base e não se trata somente de finais de linha.
  Esses quatro arquivos entram na lista de modificados para revisão; não houve
  edição manual deles nem atualização dos pacotes. Não foi feita restauração
  especulativa de campos serializados. O build terminou sem avisos e o executável
  foi observado funcionando com o novo HUD em Full HD.
- Divergência URP anterior permanece: manifest pede 17.6.0 e lock registra 17.5.0.
  Não foram feitas atualizações de pacotes; testes/build passaram com o ambiente
  instalado. Inimigos, área de escalada, perigo e saída ainda usam parte da
  geometria provisória de teste. Sem parallax, inventário, alquimia, NPCs ou fases novas.

### Execução manual

1. Abrir o projeto `JacqGame/` na Unity **6000.5.8f1** e a cena
   `Assets/Scenes/Sandbox/Sandbox.unity`. Não reconstruir a cena original.
2. Na aba **Game**, selecionar **Full HD (1920x1080)**, entrar em Play e iniciar
   nova partida. A/D ou setas andam; Shift corre; Espaço pula; W/S escala; ESC pausa.
3. Tocar lateralmente o inimigo roxo à esquerda, voltar para o chocolate em X=-4
   e observar a cura limitada a três. Ervas mantêm pontos/contagem; lanternas
   ativam checkpoints. O trecho X=9..12 pode ser atravessado no piso.
4. Correr para consumir energia, parar/andar para recuperar e tocar nos frascos
   roxos para +40. Sem energia, manter Shift e confirmar que ainda pode andar/pular.
5. Chegar à saída em X=33 para vitória. Menu de pausa permite reiniciar/retornar.
   Para repetir a travessia assistida, usar **Start Presentation Walkthrough** e
   despausar o Editor a cada parada. Para testes, **Run All Play Mode Tests**.
6. Para Windows, executar `JacqGame/Builds/Sandbox/JacqGame.exe`, mantendo a pasta
   `_Data`, UnityPlayer.dll e demais arquivos do build juntos. Não há configuração
   manual pendente. Personalização dos recursos fica no PlayerEnergy do prefab,
   dos efeitos nos Collectible2D e dos visuais nos respectivos filhos.

## Poses provisórias da personagem jogável (07/12/2026)

Consultados AGENTS.md, REQUIREMENTS.md e este histórico. Branch `luan` confirmada
pela leitura de `.git/HEAD`; nenhum comando/operação Git realizado.

### Arte e integração

- Fonte: `Assets/Sprites/Art/Ficha de Personagem_ Jacq, Heroína Boticária.png`,
  original preservado junto de seu `.meta`. Extraídas as poses pequenas dos
  painéis **Idle, Walk, Run, Jump e Hurt**, sem usar o retrato grande.
- Entregues cinco PNGs RGBA em `Assets/Sprites/Art/JacqPlayerPoses/Jacq_*.png`.
  Canvas comum **256×256**, pés na linha **Y=16** a partir da base, centralização
  horizontal da silhueta, sem reamostrar/redesenhar os pixels da personagem.
  A pose Jump continua naturalmente mais baixa por estar com as pernas dobradas.
- O novo menu `JacqGame > Sandbox > Extract and Apply Player Poses` reproduz os
  recortes diretamente da ficha: máscara do quadriculado exterior, remoção da
  sombra cinza na base, filtro de componentes soltos e remoção da linha de
  velocidade que encostava na pose Run. Não inclui textos, bordas ou efeitos
  externos da ficha. Detalhes brancos internos, como olhos, são preservados.
- Importação: **Sprite / Single, Point, Compression None, sem mipmaps,
  Alpha Is Transparency, PPU 128, pivot customizado (0,5; 0,0625)**.
- Prefab `SandboxPlayer`: reutilizado o mesmo filho e SpriteRenderer, renomeado
  de `Temporary Rectangle` para **Character Visual**. Posição local **(0; -0,7; 0)**,
  escala **(0,95; 0,95; 1)**. Root, Rigidbody2D, CapsuleCollider2D e motor não
  foram escalados nem substituídos. A cena herda a alteração do prefab.
- Animator e controller **SandboxPlayer.controller** existentes reutilizados,
  com cinco clips de pose estática em `Assets/Animations/JacqPlayerPoses/`.
  Transições sem blend/exit time: Idle parado, Walk em movimento, Run com Shift,
  Jump no ar e Hurt com prioridade após dano. Não foram inventados frames novos.
- `PlayerAnimationPresenter` continua enviando os parâmetros existentes;
  acrescentados referência ao SpriteRenderer, flipX pela direção da entrada e
  bool Hurt. **Hurt Pose Seconds = 0,35**, ajustável no Inspector. O piscar usa
  o PlayerLifeController existente, com os mesmos 1,5 s de invulnerabilidade.
  Ao salvar o prefab, Unity explicitou seus defaults já vigentes de knockback
  (6; 5), trava 0,25 s e frequência de piscar 12; não houve mudança de valores.
- Nenhuma alteração na cena Sandbox, enquadramento 6,5/16:9, background, chão,
  plataformas, mecânicas, inimigos ou dependências. `.meta` preexistentes intactos.

Foi tentada a ferramenta built-in **image_gen** para os recortes, mas os cinco
rascunhos reinterpretaram detalhes e **não foram usados nos assets finais**.
O conjunto de prompts pediu, para cada painel IDLE/WALK/RUN/JUMP/HURT, extrair
somente a personagem com alpha real, preservar pose/cores/detalhes e remover
quadriculado/texto/borda/sombra/efeitos. O método final copia os pixels da fonte
com C#/Texture2D; não usa API/CLI de imagem, dependências adicionais ou Python
para editar imagens. Rascunhos descartados ficaram apenas em Logs, ignorado.

### Validação executada

- **Aba Game em Play Mode / Full HD 1920×1080:** oito verificações com entrada
  real simulada no Input System e contato com o inimigo estático existente:
  Idle, Walk (5 u/s), Run (8 u/s), Jump (velocidade vertical positiva), retorno
  a Idle, Walk para a esquerda/flipX, Hurt e recuperação para Idle.
- Contato reduziu 3 para 2 vidas, aplicou knockback **(6; 5)**, exibiu Hurt com
  alpha **0,30** durante o piscar e depois recuperou alpha 1/invulnerabilidade
  encerrada. Animator e sprite foram verificados em cada etapa, sem forçar
  estados, dano, teletransportes ou vidas pela ferramenta de inspeção.
- Registro: `JacqGame/Logs/PlayerPoseWalkthrough.txt`: **8/8 verificações**.
  As primeiras tentativas pararam ao verificar Run depois de alcançar a lateral
  da plataforma baixa (velocidade resolvida para zero pela colisão). A hipótese
  inicial de perda de foco não explicou essa parada; o diagnóstico confirmou
  a colisão. O trecho de corrida foi encurtado para observar a pose em área
  livre, sem alterar a plataforma. A ferramenta também foca Game ao continuar.
- Executada a suíte completa existente: **23 aprovados, 0 falhas, 0 ignorados**,
  duração 20,42 s; resultado de 07/12 às 23:16 (UTC−3). Atualizados
  `PlayerMovementTests` e `CombatTests` para conferir Walk/Run/Idle/Jump,
  orientação horizontal e Hurt no prefab real, além da física já testada.
  XML: `JacqGame/Logs/SandboxPlayModeResults.xml`. **Build não reexecutado**.
- SHA-256: original conceitual, fundo e demais PNGs anteriores, todos os `.meta`
  preexistentes, cena, dependências e ProjectSettings intactos. Comparação dos
  blocos do prefab confirmou Rigidbody2D, collider, motor e root transform iguais.
- Leitura dos PNGs com decodificador PNG da biblioteca padrão confirmou
  256×256, alpha 0/255, pés na mesma linha e todas as cores visíveis pertencentes
  à paleta original. Pillow não está instalado; não foi instalado para este trabalho.

### Como conferir e personalizar

Abrir `Assets/Scenes/Sandbox/Sandbox.unity`, escolher **Full HD (1920x1080)** na
aba Game, entrar em Play e iniciar nova partida. Testar A/D ou setas, Shift,
Espaço e tocar lateralmente o inimigo roxo à esquerda do spawn para ver Hurt,
perda de coração, knockback e piscar. Os pés devem coincidir com a grama.

Para inspeção repetível, executar `JacqGame > Sandbox > Validate Player Poses in
Game`; o Editor pausa em cada uma das oito etapas. Continuar pelo botão Pause
e encerrar pelo botão Play ao final. A ferramenta é exclusiva do Editor.
No prefab, ajustar somente **Character Visual** para tamanho/posição da arte;
em **PlayerAnimationPresenter**, configurar a duração de Hurt. Os clips e as
transições do controller existente podem ser editados normalmente no Animator.
Não há configuração manual pendente para executar a Sandbox com a personagem.

## Refinamento do céu em Full HD / 16:9 (07/12/2026)

Esta seção substitui o enquadramento e o aviso sobre menus da seção anterior.
AGENTS.md, REQUIREMENTS.md e o histórico foram consultados. Branch `luan`
conferida por leitura de `.git/HEAD`; nenhum comando/operação Git executado.

- Fundo mantido exatamente em **(13; 5,292; 5)**, escala **(2,1; 2,1; 1)**,
  na hierarquia `Environment/Background/Background_Village`. PNG e importação
  preservados. A superfície da grama permanece em **Y=0**.
- **Orthographic Size 6,5**, maior valor do intervalo solicitado, testado e
  mantido. Em 1920×1080, o viewport mede **23,111×13 unidades** e cabe na arte
  de 45,612×15,204 unidades, sem necessidade de reduzir o zoom para 6,3.
- CameraFollow2D: offset **(2; 4,8; -10)**; suavização existente 0,18 preservada.
  No piso, centro vertical aproximadamente **5,51**, mostrando até Y=12,01
  (antes, aproximadamente Y=10,51). Isso revela mais céu e copas.
- Limites compartilhados do fluxo/acompanhamento: **Rect(-9,7; -2,2; 45,4; 14,9)**.
  Em 16:9, o centro da câmera fica entre X=1,856..24,144 e Y=4,3..6,2.
  A ilustração excede esses limites em 0,106 unidade em cada lateral,
  0,110 abaixo e 0,194 acima. Mesmo no limite superior, o piso continua visível.
- Os menus **Apply Village Background** e **Start Presentation Walkthrough**
  utilizam agora o mesmo preset atualizado de `SandboxBackgroundBuilder`.
  O percurso também registra resolução/tamanho da câmera e reenvia o estado
  do teclado virtual para continuar após mudanças de foco do Editor.

### Validação executada

Executados os dois menus atualizados na Unity 6000.5.8f1, com a aba **Game**
configurada em **Full HD (1920x1080)**. Percurso em Play Mode com controles
reais simulados pelo Input System: esquerda X=-8,20, checkpoint X=7,56, salto
do buraco, centro X=18,86, direita X=31,46 e vitória X=32,26. O log confirmou
**1920×1080, aspecto 1,778 e tamanho 6,50** em todas as paradas. Nenhum viewport
escapou da ilustração durante a execução. Resultado: **3 vidas, 300 pontos,
3 itens**. Play Mode encerrado após observar a vitória.

Registro: `JacqGame/Logs/SandboxPresentationWalkthrough.txt` (pasta ignorada).
Comparação da cena antes/depois encontrou apenas quatro blocos alterados:
câmera, transform da câmera e limites nos dois componentes. Fundo, colliders,
Rigidbody2D, jogador, plataformas e demais objetos permanecem iguais.
SHA-256 confirmou todos os PNGs, `.meta`, scripts de runtime/testes e arquivos
de dependências intactos. Somente dois scripts de Editor foram modificados.
Suíte de testes e build Windows não foram reexecutados nesta alteração visual.

Para conferir manualmente: abrir `Assets/Scenes/Sandbox/Sandbox.unity`, selecionar
**Full HD (1920x1080)** na aba Game e entrar em Play. O preset da Game View é
local do Editor, portanto pode precisar ser selecionado em outra máquina.
Os dois menus citados já podem ser usados sem restaurar o enquadramento antigo.
O percurso pausa em cada parada; usar o botão Pause para continuar ou
`JacqGame > Sandbox > Continue Presentation Walkthrough`.
A grama desenhada sobre o buraco físico X=9..12 foi mantida conforme solicitado.
Sem parallax, novas mecânicas ou alterações de resolução nas Player Settings.

## Visão mais afastada da vila (07/12/2026)

Ajuste feito nos objetos/configurações da cena Sandbox, preservando o PNG original,
o tamanho do jogador, os colliders, os prefabs e todos os scripts existentes.
Nenhum comando Git executado; branch `luan` conferida somente lendo `.git/HEAD`.

### Comparação e configuração escolhida

- Testada **escala 1,8 + Orthographic Size 6,0** na aba Game em Play Mode. A vila
  ficou mais visível, mas apareceu faixa vazia à esquerda. Com PPU 100, a imagem
  teria **39,096×13,032 unidades**, menos que as **44 unidades** de chão físico
  (X=-9..35). Mudar apenas os limites para esconder a faixa deixaria parte da
  fase/jogador fora do enquadramento. Essa combinação foi descartada.
- Configuração intermediária salva: **escala proporcional (2,1; 2,1; 1)** e
  **câmera ortográfica 6,0**. A altura visível passou de 9 para 12 unidades;
  construções e personagem ocupam menos tela, mantendo seus tamanhos físicos.
- `Environment/Background/Background_Village`: posição **(13; 5,292; 5)**,
  tamanho **45,612×15,204 unidades**. Extremos: X=-9,806..35,806 e
  Y=-2,310..12,894. A linha 614 da imagem continua alinhada a **Y=0**.
- CameraFollow2D: offset **(2; 3,8; -10)**, suavização existente mantida. Câmera
  começa aproximadamente em **(3,54; 4,52; -10)** na Game View observada.
- Camera Bounds no acompanhamento e no fluxo: **Rect(-9,7; -2,2; 45,4; 13,2)**,
  isto é, X=-9,7..35,7 e Y=-2,2..11. Com tamanho 6, o centro vertical fica
  limitado a **3,8..5,0**, evitando que o chão desapareça durante pulos comuns.
- Spawn continua (-5,5; 0,72; 0). Renderers do chão principal continuam ocultos;
  colliders, plataformas, buraco, obstáculos, inimigos e checkpoints preservados.
  A limitação visual da grama contínua sobre o buraco X=9..12 continua válida.

### Verificação visual

Comparação feita na **aba Game em Play Mode**, incluindo a faixa vazia do teste
1,8. A configuração 2,1/6,0 foi percorrida com os controles reais via teclado
virtual do Input System, com paradas para observar esquerda, centro e direita.
O registro final está em `JacqGame/Logs/SandboxPresentationWalkthrough.txt`.
Percurso concluído da esquerda (X=-8,20) até a vitória (X=32,26), com paradas
em X=7,56, 18,86 e 31,46. Resultado: **3 vidas, 300 pontos e 3 itens**.
Nenhum limite visível da câmera escapou da ilustração durante a execução.
Play Mode encerrado após confirmar a tela de vitória. A primeira tentativa
do percurso foi interrompida porque o teclado virtual perdeu seu estado após
alternar o foco do Editor; a repetição completa reenviou os eventos de entrada,
sem teletransportes ou alterações de vida/física.

Os limites também foram conferidos matematicamente para 4:3, 16:9, 21:9 e 32:9;
nenhum viewport nesses formatos ultrapassa o fundo. O percurso visual efetivo
usou a Game View livre de aproximadamente **2,207:1**. Não são alegados testes
jogados nos outros formatos. A suíte automatizada completa e o build Windows
não fazem parte desta edição de configurações.

Para abrir o resultado, usar a cena Sandbox salva e o Play normal. Os utilitários
antigos **Apply Village Background** e **Start Presentation Walkthrough** ainda
reaplicam o preset anterior 2,4/4,5; não foram alterados, respeitando o pedido de
limitar esta edição a configurações/objetos da Unity. Não usar esses comandos
para restaurar o enquadramento atual. A ferramenta temporária usada para aplicar
e comparar as configurações foi removida após a inspeção, sem mudanças permanentes
em código ou no PNG.

Conferência final por SHA-256: todos os scripts, `.meta` preexistentes, PNGs e
arquivos de dependências da linha de base permaneceram idênticos. A comparação
dos blocos serializados da cena encontrou somente cinco blocos alterados:
transform do fundo, câmera, transform da câmera e limites nos dois componentes.
Nenhum bloco de Rigidbody2D/collider, transform do jogador ou prefab foi alterado.

## Correção de apresentação da Sandbox (07/12/2026)

Esta seção substitui o enquadramento do fundo descrito abaixo. Consultados
AGENTS.md, REQUIREMENTS.md e o histórico antes da edição. Branch `luan` confirmada
somente pela leitura de `.git/HEAD`; **nenhum comando/operação Git foi executado**.

### Alinhamento e câmera

- Mantida a imagem `Assets/Sprites/Art/Vila Imperial em Flor de Cerejeira.png`,
  sem alterar seus pixels, proporção, importação pixel art ou arte conceitual.
- A linha plana superior da grama foi medida na linha **614** da imagem, a partir
  do topo (origem de imagem superior). Ela agora coincide com o topo dos colliders
  do chão em **Y=0**, em vez de centralizar a imagem pela área da câmera.
- `Environment > Background > Background_Village`: posição **(13; 6,048; 5)**,
  escala uniforme **(2,4; 2,4; 1)**, tamanho **52,128×17,376** unidades. Extremos
  aproximados: X=-13,064 a 39,064; Y=-2,640 a 14,736. Sorting Default/-1000 mantido.
- Desativado somente o **SpriteRenderer** de `Test Geometry/Ground Left`,
  `Test Geometry/Ground Right` e `Combat Examples/Chase test ground`. Os três
  colliders, posições e tamanhos continuam idênticos; plataformas elevadas,
  obstáculos, inimigos, coletáveis, escada e checkpoint continuam presentes.
- Main Camera ortográfica: tamanho **4,5** (antes 5,5), viewport com 9 unidades
  de altura. CameraFollow2D: offset **(2; 1,8; -10)**, antecipando horizontalmente
  o caminho e mantendo a superfície no quarto inferior da tela. Suavização
  existente preservada; nenhum código de câmera/runtime foi alterado.
- Camera Bounds do fluxo e do acompanhamento: **Rect(-10; -2,4; 46; 13,4)**,
  isto é, X=-10..36 e Y=-2,4..11. A margem inferior da imagem fica 0,24 unidade
  além da área permitida. A câmera acompanha saltos/áreas altas dentro dos limites.
- Jogador e Initial Spawn começam em **(-5,5; 0,72; 0)**, acima da grama, antes
  das plataformas e com espaço de visão para a direita. O prefab do jogador não
  foi editado, assim como seus parâmetros de movimento/vida/dano.

### Validação na aba Game em Play Mode

Executado um percurso completo com **teclado virtual do Input System**, acionando
A/D e Espaço no leitor existente, usando a física real. Nenhum teleporte, mudança
de vidas, invulnerabilidade artificial ou alteração das mecânicas foi usado no
percurso. O utilitário de Editor pausa para inspeção em Game e permite continuar
pelo menu **JacqGame > Sandbox > Continue Presentation Walkthrough**.

Registro real em `JacqGame/Logs/SandboxPresentationWalkthrough.txt` (ignorado):

| Trecho inspecionado | Posição do jogador | Câmera (X/Y) | Resultado |
| --- | --- | --- | --- |
| Início | -5,50 / 0,71 | -0,07 / 2,52 | Grama alinhada, enquadramento inicial coberto |
| Extremidade esquerda | -8,20 / 0,70 | -0,07 / 2,52 | Personagem sobre a grama, sem margem vazia |
| Checkpoint | 7,56 / 0,70 | 9,56 / 2,51 | Plataformas percorridas; 200 pontos e 2 itens |
| Após salto do vão e patrulha | 18,86 / 0,70 | 20,86 / 2,51 | Vão atravessado; 300 pontos e 3 itens |
| Extremidade direita/perseguidor | 31,46 / 0,70 | 26,07 / 2,51 | Limite horizontal respeitado; fundo cobre a tela |
| Saída / Vitória | 32,26 / 0,70 | 26,07 / 2,51 | Vitória; 3 vidas, 300 pontos, 3 itens |

A Game View observada tinha proporção livre **2,207:1**. O viewport foi conferido
contra os limites reais da imagem em cada atualização do percurso, incluindo os
saltos: nenhuma borda escapou do fundo. Também conferidos matematicamente os
extremos dos limites em 4:3, 16:9, 21:9 e 32:9; todos permanecem cobertos. Essas
conferências matemáticas não são apresentadas como percursos jogados nesses
outros formatos. Play foi encerrado depois da vitória.

### Limitação visual do buraco

**A imagem tem grama contínua, inclusive sobre o vão físico X=9..12.** O buraco
continua sem collider, e a faixa de dano/respawn em Y=-4 permanece funcional,
mas o vazio não é representado na arte. Isso também ocorre onde a imagem se
estende além das pontas físicas do chão. Nenhuma plataforma invisível foi criada
para acompanhar a grama. Para representar esses vazios visualmente será preciso,
em outra etapa, separar/recortar a faixa de chão ou fornecer tiles/máscaras.
Não foram alterados os pixels do fundo nem implementados parallax ou mecânicas.

### Arquivos e repetição

- Modificados `Assets/Scripts/Editor/SandboxBackgroundBuilder.cs`,
  `Assets/Scenes/Sandbox/Sandbox.unity` e este `DEVELOPMENT.md`.
- Novo `Assets/Scripts/Editor/SandboxPresentationWalkthrough.cs` e `.meta`,
  exclusivamente de Editor, para repetir a validação pelo menu **Start
  Presentation Walkthrough**. O menu aplica a apresentação, entra em Play e usa
  controles reais; continuar em cada pausa e selecionar a aba Game se necessário.
  Encerrar Play remove o teclado virtual. Isso não integra o executável final.
- **Apply Village Background** reaplica o alinhamento, tamanho/limites da câmera,
  spawn e ocultação dos três renderers de chão, sem duplicar objetos.
- Comparação do YAML com a cópia local anterior: nenhum bloco de Collider2D ou
  Rigidbody2D mudou. Hashes dos scripts de runtime e das imagens preservados.
  GUIDs/metadados anteriores preservados; dependências não alteradas.
- Compilação do utilitário e percurso em Game executados. A suíte de 23 testes
  e o build Windows não foram reexecutados nesta alteração de apresentação;
  os resultados históricos abaixo não são uma nova execução. Nenhuma operação
  Git foi feita, inclusive para consultar diferenças ou status.

## Fundo visual da Sandbox (07/12/2026)

Adicionada a imagem fornecida `Assets/Sprites/Art/Vila Imperial em Flor de
Cerejeira.png` (2172×724) como cenário estático da Sandbox. A pasta real é
`Assets/Sprites/Art`, não `Assets/Art`; o arquivo permaneceu no local original.
A ficha `Ficha de Personagem_ Jacq, Heroína Boticária.png` permanece somente como
arte conceitual no projeto e não foi atribuída ao player.

- Hierarchy: `Environment > Background > Background_Village`. A hierarquia
  existente da gameplay foi preservada; nenhum objeto físico foi reparentado.
- Importação do fundo: Sprite (2D and UI), Single, PPU 100, Full Rect, Point,
  Compression None, mipmaps desativados, NPOT None, limite de importação 4096
  para preservar a resolução original e Wrap Mode Clamp.
- SpriteRenderer: Sorting Layer `Default`, Order in Layer **-1000**, cor branca
  sem tint; material padrão não iluminado. Sem Collider2D ou Rigidbody2D.
- Transform: posição mundial **(13, 3, 5)**; escala proporcional aproximadamente
  **(2,486188; 2,486188; 1)**. O sprite ocupa **54×18 unidades**, de X=-14 a X=40
  e Y=-6 a Y=12, cobrindo os limites de câmera existentes (-12,-6,50,18).
- Main Camera preservada: ortográfica, tamanho 5,5, alvo, offset e limites sem
  alterações. Não foi implementado parallax ou acompanhamento próprio do fundo.
- Novo utilitário de Editor `Scripts/Editor/SandboxBackgroundBuilder.cs`, menu
  **JacqGame > Sandbox > Apply Village Background**, aplica a importação e
  recalcula escala/posição pelos limites configurados da fase. Reutiliza o mesmo
  objeto em chamadas seguintes e salva a cena. Não modifica scripts de runtime.

Verificação executada na Unity 6000.5.8f1: compilação do utilitário, importação,
cobertura dos limites, ordenação e visualização pela Main Camera em Play Mode;
menu e início de partida por clique funcionando com o fundo. Play encerrado ao
final. Os pixels das duas imagens e os scripts de runtime foram preservados.
Não foram reexecutados os testes automatizados nem o build Windows nesta edição
visual; os resultados anteriores abaixo continuam históricos. Nenhuma configuração
manual é necessária para abrir a Sandbox salva. Branch `luan`, dependências e
metadados anteriores preservados; sem operações Git de publicação/integração.

## Estado atual: vidas, dano e combate (06/12/2026)

Esta seção substitui as regras de dano e posições de teste do histórico abaixo.
AGENTS.md, REQUIREMENTS.md e DEVELOPMENT.md foram lidos antes de iniciar. Branch
confirmada: `luan`. A árvore já continha a implementação da etapa anterior, ainda
sem commit; essas alterações foram preservadas e ampliadas. Não foram alteradas
dependências nem executados commit, push, merge, reset ou rebase.

### Implementação e regras atuais

- `GameSession` continua sendo a única dona das vidas. O padrão é **3**; em
  `LevelFlowController > Starting Lives`, configurar também o máximo recuperável.
  `Heal` só atua durante Playing e limita a cura ao máximo, sem ressuscitar depois
  de Game Over. Pontuação de inimigos usa a contagem já existente, sem criar outro
  sistema de pontos.
- `HUDPresenter` cria um coração para cada vida máxima (três por padrão), com
  corações cheios/vazios. `HeartGraphic` desenha a geometria diretamente na UI,
  sem depender de fonte, imagem externa ou pacote novo. O evento Changed atualiza
  os corações na própria chamada de dano/cura; pontos e itens continuam no HUD.
- `PlayerLifeController`: dano de contato perde uma vida **sem teletransportar**.
  Aplica velocidade de knockback horizontal contrária à origem do impacto e para
  cima; o motor respeita essa velocidade durante um bloqueio de controle de
  0,25 s. Padrão de velocidade: X=6/Y=5. Valores editáveis no Inspector.
- Invulnerabilidade padrão de **1,5 s**, configurável, com frequência de piscar
  também configurável. Contato contínuo não drena vidas a cada frame. O tempo de
  proteção é o tempo do jogo, portanto pausa congela sua duração.
- **Morte** agora só dispara quando as vidas chegam a zero. Dano normal usa o som
  de dano; Game Over também dispara o evento/som de morte. A configuração de
  telas, input e física continua sendo responsabilidade do fluxo já existente.
- `DamageSource2D > Return To Checkpoint`: desligado para obstáculos, ligado na
  faixa de vazio. Cair no vazio perde uma vida e retorna ao checkpoint/início,
  zerando velocidade e reposicionando a câmera. Se o jogador cair durante a
  proteção de um dano anterior, retorna à segurança **sem cobrar outra vida pelo
  mesmo impacto**. A proteção não impede o retorno, evitando escapar da faixa de
  vazio. Itens e pontuação da tentativa continuam preservados no respawn.
- `Collectible2D` foi ampliado com `Healing Lives`: zero mantém o comportamento de
  pontuação anterior; positivo faz cura. O coletável permanece na cena quando as
  vidas estão cheias, pode curar durante invulnerabilidade, consome uma única vez
  e mantém os eventos/flash/som existentes. Os exemplos de cura concedem 1 vida,
  0 pontos e 0 itens; não há uma segunda implementação de pickup.
- `EnemyContact2D`: contato comum a todos os inimigos; decide pisão pela velocidade
  descendente, posição dos pés no passo de física anterior e sobreposição por
  cima. Contatos laterais/inferiores causam dano. `Can Be Stomped`, tolerância do
  topo, velocidade mínima de queda, pontos e impulso do rebote são configuráveis.
  Padrão: 200 pontos, rebote vertical de 8 unidades/s. Marca derrota antes dos
  eventos, desliga hitbox/visuais e movimento, impedindo pontuação duplicada.
- **Estático:** prefab com Rigidbody2D cinemático e EnemyContact2D, sem componente
  de locomoção. **Patrulheiro:** reaproveita PatrolEnemy2D e seus dois pontos;
  retorna ao chegar a eles ou encontrar parede/borda. **Perseguidor:** detecta
  jogador pelo raio (4), perde alvo fora do raio maior (6), retorna à posição
  inicial e volta a detectar após chegar. Velocidade, distâncias, máscaras e
  Animator opcionais ficam no Inspector; raios aparecem nos Gizmos de seleção.
- `EnemyGroundMovement2D` concentra deslocamento horizontal e sensores usados
  por patrulha/perseguição. Os sensores consideram terreno sólido estático,
  ignorando triggers, jogador e outros corpos móveis. Esta base é para
  **plataformas horizontais**: não pula, não navega em torno de paredes nem sobe
  escadas. Se o retorno estiver bloqueado, o perseguidor para com segurança.
- `GameAudio` reaproveita os WAVs existentes: cura usa coleta; derrota do inimigo
  usa o tom de coleta e o rebote usa pulo. Volumes continuam centralizados. Não
  foram adicionados assets externos nem escolhidos sons/arte definitivos.

### Sandbox e personalização pelo Inspector

1. Abrir `JacqGame/` na Unity **6000.5.8f1** e aguardar importação/compilação.
2. Abrir `Assets/Scenes/Sandbox/Sandbox.unity`, ou usar **JacqGame > Sandbox >
   Create or Open**. A ampliação é aditiva e não duplica objetos em chamadas
   seguintes. A cena entregue já está salva/configurada, com `Combat Examples`.
3. Entrar em Play e clicar **Iniciar nova partida**. Na Game View usar Fit/1x se
   o zoom cortar a interface. Observar os três corações no alto à esquerda.
4. Encostar lateralmente no estático **magenta em X=-7**, patrulheiro **laranja
   entre X=13–18** ou perseguidor **vermelho em X=27**. Conferir perda de um coração,
   empurrão para longe, piscar e proteção. Repetir contato somente após 1,5 s.
5. Pular e descer sobre a cabeça de cada um: deve desaparecer, conceder 200 pontos
   uma única vez e impulsionar o jogador. Tentar contato por baixo/lado: deve
   causar dano. Para testar inimigo resistente, desligar `Can Be Stomped` antes
   de Play. O corpo usa BoxCollider2D com **Is Trigger** e Rigidbody2D cinemático.
6. Pegar as **cruzes verdes em X=-4 e X=22** com vida faltando. Recuperam um coração;
   com vidas cheias permanecem disponíveis. Losangos cinza continuam pontuando.
7. Ativar o checkpoint **azul em X=7,5**. Cair no vão **X=9–12**, sobre a zona em
   Y=-4: conferir perda de uma vida e retorno ao checkpoint. Testar também cair
   logo após sofrer dano; o retorno acontece mesmo protegido, sem perda extra.
8. Aproximar-se do perseguidor em X=27, mover-se para fora do raio maior e observar
   retorno ao início. Terreno de teste foi estendido até X=35. A saída de vitória
   foi movida de X=19 para **X=33** para permitir testar a perseguição antes dela.
9. Para testar sensores de patrulha na cena, temporariamente colocar um
   BoxCollider2D sólido no caminho ou mover o ponto direito para além da borda
   do terreno. O inimigo deve inverter antes do obstáculo/vazio. Os testes
   automatizados fazem ambas as configurações em uma arena isolada.
10. Gastar todas as vidas, respeitando os intervalos: verificar Game Over e Nova
    Partida restaurando três corações, inimigos e coletáveis. Testar ESC/Continuar,
    Reiniciar Fase e o checkpoint com dano/cura. Reinício restaura a cena e mantém
    vidas restantes, como antes; Nova Partida restaura vidas e zera totais.

Para Jacqueline montar novos exemplos, arrastar os prefabs abaixo. Para patrulha,
ajustar **Left Point/Right Point em coordenadas do mundo**, na mesma altura do
corpo; são pontos absolutos e não offsets do prefab. Ajustar máscara Terrain
Layers e profundidade/antecipação dos sensores conforme o terreno. Usar somente
um comportamento de movimento por inimigo. Para perseguição, Home Position é
capturada da posição inicial ao entrar em Play; não exige referência ao jogador.

Novos coletáveis/inimigos devem ser incluídos nos arrays **Collectibles/Enemies**
do GameAudio da fase para conectar os sons. Não há código a editar; GameAudio,
clips, volumes e UnityEvents de coleta/derrota são atribuíveis no Inspector.
Os exemplos da Sandbox já possuem essas referências. Nos prefabs de cura,
configurar Healing Lives e deixar Points/Item Count em zero quando não houver
recompensa adicional. Em obstáculos de contato, manter Return To Checkpoint
desligado; em zonas de vazio, ligar e garantir que cubram a área de queda.

### Arquivos desta etapa

Relativos a `JacqGame/Assets/`, exceto DEVELOPMENT.md. Preservados os caminhos e
GUIDs de todos os assets anteriores; assets novos recebem `.meta` da Unity.

| Situação | Arquivos |
| --- | --- |
| Scripts novos | `Scripts/Player/EnemyContact2D.cs`, `EnemyGroundMovement2D.cs`, `ChaseEnemy2D.cs`; `Scripts/UI/HeartGraphic.cs`; `Scripts/Editor/SandboxCombatBuilder.cs` |
| Scripts ampliados | `Scripts/Core/GameSession.cs`, `GameAudio.cs`; `Scripts/Health/PlayerLifeController.cs`, `DamageSource2D.cs`; `Scripts/Player/PlayerController2D.cs`, `PatrolEnemy2D.cs`; `Scripts/Collectibles/Collectible2D.cs`; `Scripts/UI/HUDPresenter.cs`, `SessionUI.cs`; `Scripts/Editor/SandboxSystemsBuilder.cs` |
| Testes | Novo `Tests/PlayMode/CombatTests.cs`; atualizado `Tests/PlayMode/SandboxSystemsTests.cs` |
| Prefabs novos | `Prefabs/SandboxStaticEnemy.prefab`, `SandboxChaseEnemy.prefab`, `SandboxHealingCollectible.prefab` |
| Assets atualizados | `Prefabs/SandboxEnemy.prefab` (migração de DamageSource para contato único); `Scenes/Sandbox/Sandbox.unity` |
| Documentação | `DEVELOPMENT.md` |

### Validação: Play Mode

Primeira execução da suíte completa na Unity 6000.5.8f1: **23 aprovados, 0 falhas, 0
ignorados**, término em **06/12/2026 às 17:13:20 (America/Sao_Paulo)**, duração
20,70 s. Arquivo real: `JacqGame/Logs/SandboxPlayModeResults.xml` (ignorado).

A inspeção visual posterior revelou falta de CanvasRenderer explícito no
componente customizado de coração. Foi corrigido o requisito do componente e o
caminho de geração da malha; o HUD foi ancorado ao topo da tela para não cortar
ícones em Game Views baixas/largas e passou a desenhar sobre o painel de menu.
O teste de HUD agora força atualização de Canvas e verifica geometria, culling
e os quatro cantos de cada ícone dentro da tela, além dos estados cheio/vazio.
Reexecução final após recompilar os assemblies atualizados: **23 aprovados, 0
falhas, 0 ignorados**, término em **06/12/2026 às 17:23:33 (America/Sao_Paulo)**,
duração 20,65 s. Três corações completos foram inspecionados visualmente em Play
Mode após a correção; Play foi encerrado ao final. A atualização por dano/cura e
a geometria/posição de tela foram confirmadas pela suíte final.

- Sete testes anteriores de movimento/input/câmera suave foram reexecutados.
- Seis de integração da cena: fluxo, pausa/volumes, coleta/respawn/reinício,
  checkpoint/Game Over, vitória e câmera/patrulha; acrescentada atualização
  síncrona dos corações por dano/cura e reprodução pelo serviço de áudio existente.
- Dez novos de combate: knockback lateral e contato contínuo protegido;
  duração real de 1,5 s, piscar, expiração e novo dano; cura/full health/limite;
  vazio, checkpoint, queda protegido, morte e bloqueio de cura no Game Over;
  pisão, rebote e pontuação única; resistência configurável; contato inferior;
  reversão em paredes; reversão antes de bordas; perseguição, perda do alvo e
  retorno. Usam prefabs reais e física em arena isolada, sem editar assets.

Repetir em **JacqGame > Sandbox > Run All Play Mode Tests** ou na assembly
JacqGame.PlayModeTests do Test Runner. A suíte foi atualizada para a regra atual:
o teste de respawn dispara vazio, pois dano de contato agora mantém a posição.

### Validação: build Windows x64

Executado novamente depois da correção visual do HUD e da suíte final:
**Succeeded, 0 erros, 0 avisos**, resumo atualizado em **06/12/2026 às 17:24:31
(America/Sao_Paulo)**, em `JacqGame/Logs/SandboxBuildResult.txt`. Executável:
`JacqGame/Builds/Sandbox/JacqGame.exe`, Development Build Windows x64. O primeiro
build desta etapa também passou, mas foi substituído pelo build com HUD corrigido.

Repetir em **JacqGame > Sandbox > Build Windows Smoke Test**. Os arquivos de build
e logs são ignorados pelo Git. Não foi executada uma partida completa neste
executável final; a validação de física/combate ocorreu nos testes de Play Mode.

Conferência final: 80 GUIDs únicos, nenhum asset sem `.meta`, nenhum `.meta`
preexistente alterado ou excluído. `git diff --check` sem erros depois de
normalizar espaços de valores YAML vazios produzidos pela Unity. Os quatro
arquivos de Settings reserializados automaticamente pelo build foram restaurados
ao conteúdo capturado antes desta etapa, preservando a configuração anterior.
Nenhuma alteração em Packages. Branch continua `luan`.

### Limites da validação

Não confundir simulação de teclado/teste de AudioSource com validação física de
gamepad ou escuta dos sons. O percurso completo com teclado físico, diferentes
taxas de frames e teste jogado do executável atualizado continuam verificações
manuais. Plataformas móveis, rampas e navegação dos inimigos fora de superfícies
horizontais não são atendidas por este motor básico. Arte e animações definitivas
continuam em aberto.

## Histórico: infraestrutura integrada da Sandbox (06/12/2026)

Esta seção substitui as limitações da primeira etapa descritas no histórico abaixo.
Trabalho exclusivamente na branch `luan`, a partir de árvore limpa. AGENTS.md,
REQUIREMENTS.md e este planejamento foram lidos antes da implementação. Nenhum
commit, push, merge, reset, rebase ou mudança de dependência foi realizado.

### Sistemas e decisões implementadas

- Movimento existente preservado: Rigidbody2D, cast de chão, coyote time, jump
  buffer e escalada por área. Adicionado Shift direito na cópia de runtime das
  ações, evento de pulo e API de teleporte que limpa velocidade, pulo pendente,
  coyote time e escalada. O asset Input Actions original não foi modificado.
- Câmera: limites retangulares configuráveis por fase, considerando altura
  ortográfica e proporção da tela. Se o viewport for maior que o limite, o eixo
  fica centralizado. Snap no respawn e no início; acompanhamento suave preservado.
- `GameSession`: vidas, pontos, itens, estado e totais consolidados. Uma instância
  criada pelo fluxo sobrevive às transições; a composição da próxima cena a
  reutiliza, sem referência estática. Sem gravação em disco.
- Cada dano aceito equivale a uma morte e perde uma vida. Havendo vidas, o jogador
  reaparece imediatamente no checkpoint (ou início), com invulnerabilidade de
  1,5 s e piscar provisório. Zero vidas bloqueia física/input e mostra Game Over.
  Não há HP adicional nem contagem de mortes no HUD. Eventos de dano e morte são
  distintos, embora ambos ocorram no mesmo dano nesta regra.
- Checkpoints alteram o ponto de respawn. **Respawn mantém os itens/pontos da
  tentativa e os objetos coletados desativados**; reiniciar fase recarrega a cena,
  descarta somente os pontos/itens dessa fase e restaura seus coletáveis/checkpoint,
  preservando vidas restantes e totais das fases já concluídas. Essa decisão
  substitui a proposta histórica de recarregar a fase inteira a cada morte.
- Coletáveis configuram pontos e quantidade, consomem uma vez e emitem evento
  C# com posição e UnityEvent no Inspector. Flash geométrico de 0,25 s e tom de coleta.
- Fluxo de fases: sequência ordenada de caminhos de cenas no Inspector, recarga,
  próxima fase e vitória na última. O mesmo componente deve existir nas futuras
  3 a 5 fases, com a mesma sequência; somente a Sandbox existe nesta entrega.
  Não foram criadas fases definitivas. A saída atual não exige todos os itens.
- HUD por evento mostra vidas, pontos e itens totais. Menu inicial sobre a Sandbox,
  pausa via ESC/Gamepad Start, continuar, reiniciar fase, voltar ao menu, nova
  partida após vitória/derrota e botões para volumes. uGUI e
  InputSystemUIInputModule usam dependências já existentes; Canvas, HUD e
  EventSystem são compostos em runtime. Pausa bloqueia física/input do jogador,
  congela tempo e limpa input, mantendo a UI responsiva e seleção inicial.
- Áudio: serviços separados de música em loop e efeitos, clips configuráveis,
  volumes independentes e eventos de pulo/dano/coleta/morte. Quatro WAVs de tons
  sintéticos gerados localmente pelo Editor, sem assets externos. Nenhuma música
  ou trilha definitiva foi escolhida; o slot Music está vazio.
- Animator: controllers neutros com estado Placeholder sem clips; presenter do
  jogador atualiza `Speed`, `VerticalSpeed`, `Grounded`, `Running`, `Climbing` e
  triggers `Jump`, `Damage`, `Death`. Inimigo atualiza `Speed`. A infraestrutura
  está conectada, mas **não há animações artísticas nem clips de movimento**.
- Inimigo geométrico: Rigidbody2D cinemático, patrulha entre dois pontos
  configuráveis e dano por contato, sem combate ou outras mecânicas.

### Arquivos desta ampliação

Todos os caminhos abaixo são relativos a `JacqGame/Assets/`, salvo indicação.
Assets novos possuem `.meta` gerado pela Unity; `.meta` preexistentes preservados.

| Tipo | Arquivos |
| --- | --- |
| Scripts novos — sessão/áudio | `Scripts/Core/GameSession.cs`, `Scripts/Core/GameAudio.cs` |
| Scripts novos — dano | `Scripts/Health/PlayerLifeController.cs`, `Scripts/Health/DamageSource2D.cs` |
| Scripts novos — coleta | `Scripts/Collectibles/Collectible2D.cs`, `Scripts/Collectibles/CollectionFeedback.cs` |
| Scripts novos — fases | `Scripts/Levels/LevelFlowController.cs`, `Scripts/Levels/Checkpoint2D.cs`, `Scripts/Levels/LevelExit2D.cs` |
| Scripts novos — apresentação/inimigo | `Scripts/Player/PlayerAnimationPresenter.cs`, `Scripts/Player/PatrolEnemy2D.cs` |
| Scripts novos — UI | `Scripts/UI/HUDPresenter.cs`, `Scripts/UI/SessionUI.cs` |
| Editor novo | `Scripts/Editor/SandboxSystemsBuilder.cs` |
| Testes novos | `Tests/PlayMode/SandboxSystemsTests.cs` |
| Scripts modificados | `Scripts/Input/PlayerInputReader.cs`, `Scripts/Player/PlayerController2D.cs`, `Scripts/Camera/CameraFollow2D.cs`, `Scripts/Editor/SandboxSceneBuilder.cs`, `Scripts/Editor/SandboxTestRunner.cs` |
| Assemblies modificadas | `Scripts/JacqGame.Runtime.asmdef`, `Tests/PlayMode/JacqGame.PlayModeTests.asmdef` (referência à uGUI instalada) |
| Assets modificados | `Scenes/Sandbox/Sandbox.unity`, `Prefabs/SandboxPlayer.prefab` |
| Prefabs novos | `Prefabs/SandboxCheckpoint.prefab`, `Prefabs/SandboxCollectible.prefab`, `Prefabs/SandboxEnemy.prefab`, `Prefabs/SandboxHazard.prefab` |
| Animator Controllers novos | `Animations/SandboxPlayer.controller`, `Animations/SandboxEnemy.controller` |
| Áudio novo | `Audio/SFX/SandboxJump.wav`, `SandboxDamage.wav`, `SandboxCollect.wav`, `SandboxDeath.wav` |
| Fora de Assets | `JacqGame/ProjectSettings/EditorBuildSettings.asset` e `DEVELOPMENT.md` |

### Execução detalhada da Sandbox

1. Abrir a pasta `JacqGame/` na **Unity 6000.5.8f1**. Aguardar importação e
   compilação. Não atualizar dependências para rodar a cena.
2. Abrir `Assets/Scenes/Sandbox/Sandbox.unity`. Alternativa:
   **JacqGame > Sandbox > Create or Open**. O gerador amplia a cena básica uma vez;
   chamadas posteriores abrem/validam sem duplicar objetos. Ele não reconstrói
   alterações manuais numa cena já ampliada. O prefab do jogador é atualizado
   no próprio caminho, mantendo GUID e metadados.
3. Verificar `Sandbox Systems` na Hierarchy: LevelFlowController, GameAudio,
   SessionUI, ponto inicial e objetos de teste. HUD e menus aparecem somente em
   Play, pois são criados por SessionUI. Nenhuma referência manual é necessária
   na Sandbox entregue. Todos os objetos usam layers padrão.
4. Entrar em **Play**, clicar na Game View e escolher **Iniciar nova partida**.
   O menu inicial mantém a simulação parada. A Sandbox foi colocada como primeira
   cena habilitada em Build Profiles; SampleScene foi mantida como outra entrada.
5. Usar A/D ou setas horizontais para andar, Shift esquerdo/direito para correr,
   Espaço para pular. Na área vertical em X=6, W/S ou setas verticais escalam;
   soltar o eixo mantém altura e sair lateralmente restaura gravidade. Espaço
   solta a escada; soltar o eixo vertical é necessário para reanexar após pular.
6. Coletar os cinco losangos (100 pontos/1 item cada): próximos de (-2;0,9),
   (-1;2,1), (2,5;3,7), (8;5) e (16;2). Observar HUD, flash e tom sintético.
7. Tocar o retângulo de dano em X=3,7, cair no vão ou tocar o inimigo que patrulha
   X=13 a X=18. Conferir perda de uma vida, retorno e invulnerabilidade. A faixa
   em Y=-4 captura quedas. O checkpoint em X=7,5 fica claro ao ativar; a partir
   dele, o retorno ocorre acima desse ponto. Nova partida começa com três vidas.
8. Pressionar ESC: testar Continuar, Reiniciar fase, Menu inicial e volumes.
   Navegação usa mouse ou ações UI de teclado/gamepad; ESC também retoma a pausa.
   Música não toca enquanto não houver clip no slot correspondente. Os volumes
   são parâmetros do serviço de áudio e permanecem durante recargas e novas
   partidas na mesma sessão; fechar o jogo restaura os valores do Inspector.
9. Chegar à faixa de saída em X=19 para exibir vitória. Gastar todas as vidas
   para Game Over. Testar nova partida nas duas telas; vidas, itens e pontos
   devem retornar ao estado inicial.
10. Encerrar Play antes de editar objetos. Para repetir a suíte, usar
    **JacqGame > Sandbox > Run All Play Mode Tests** ou Test Runner, assembly
    `JacqGame.PlayModeTests`, PlayMode. O XML é salvo em
    `JacqGame/Logs/SandboxPlayModeResults.xml`, ignorado pelo Git.
11. Para repetir o build técnico Windows, usar **JacqGame > Sandbox > Build
    Windows Smoke Test**. Saída em `JacqGame/Builds/Sandbox/JacqGame.exe` e resumo
    em `JacqGame/Logs/SandboxBuildResult.txt`, ambos ignorados pelo Git. O menu
    gera um Development Build com a Sandbox; não é o executável final de entrega.
    A Game View estava em zoom 2x no Editor: usar Fit/1x para ver toda a interface.

### Configurações manuais para reutilização futura

- Jogador: ajustar velocidades, impulso, gravidade, máscaras e tolerâncias no
  PlayerController2D; invulnerabilidade no PlayerLifeController. As vidas iniciais
  são configuradas em LevelFlowController antes de iniciar a sessão.
- Novas fases: atribuir jogador, Initial Spawn, CameraFollow2D e Camera Bounds ao
  LevelFlowController; configurar `Level Scenes` com os caminhos completos na
  mesma ordem em todas as fases e adicioná-las habilitadas ao Build Profiles.
  A primeira entrada é o início da partida. Não adicionar cenas inexistentes.
- Triggers de checkpoint: BoxCollider2D com Is Trigger, spawn offset em área
  segura; DamageSource2D aceita trigger ou colisão sólida. Coletáveis e saída
  também exigem trigger e contato com o jogador com PlayerLifeController.
- Ao colocar mais coletáveis numa fase, atribuí-los ao array Collectibles do
  GameAudio para ouvir coleta. Conectar UnityEvents conforme necessário; a coleta
  e HUD não dependem de áudio. Nas novas cenas, atribuir Flow e Audio Service
  no SessionUI, player/life/fontes/clips no GameAudio e desativar Play On Awake
  nas fontes. Na Sandbox, essas referências já estão preenchidas.
- Animator: substituir Placeholder por estados/clips próprios quando definidos,
  mantendo os nomes/tipos dos parâmetros acima ou ajustando o presenter. Não
  ativar root motion para comandar a física. Ajustar os dois pontos absolutos da
  patrulha ao instanciar o prefab do inimigo em outra posição/fase.
- Layers, matriz de colisão, novos sons e música continuam decisões de futuras
  fases. Não são necessárias mudanças manuais de pacotes ou layers na Sandbox.

### Investigação separada: URP

Reconfirmado nesta ampliação: manifest solicita **17.6.0**; packages-lock, cache
`com.unity.render-pipelines.universal@73b4c4ff130e/package.json` e o pacote incluído
em `6000.5.8f1/Editor/Data/Resources/PackageManager/BuiltInPackages/` declaram
**17.5.0**, com `unity: 6000.5`. A instalação/cache explicam a resolução local,
mas a intenção de 17.6.0 no manifest permanece divergente. Nenhum arquivo em
Packages foi alterado. Alinhar versões continua dependente de autorização.

### Verificações desta ampliação

- Compilação de runtime, Editor e testes executada na Unity 6000.5.8f1. Avisos de
  APIs obsoletas nas buscas de objetos foram corrigidos para as APIs de 6.5.
- Primeira execução: **12 aprovados, 0 falhas**. Depois, foi adicionada preservação
  dos volumes entre cenas e uma asserção que verifica esse comportamento.
  Segunda execução: **12 aprovados, 0 falhas**, XML com término em
  **06/12/2026 às 16:25:41 (America/Sao_Paulo)**.
- Os sete testes prévios cobrem input virtual, movimento, corrida, pulos,
  tolerâncias, escalada e câmera suave. Os cinco novos testes carregam a cena
  real e cobrem menu/início, pausa por ESC virtual, física desabilitada, botões,
  volumes e persistência; coleta única, retenção no respawn, reinício da fase;
  checkpoint, trigger de dano, invulnerabilidade, Game Over e nova partida;
  trigger de vitória, consolidação única, menu e nova partida; limites da câmera
  e deslocamento da patrulha. Não comprovam gamepad físico ou fases inexistentes.
- Inspeção visual em Play Mode: menu inicial, HUD, geometria, jogador e início
  pelo clique real no botão. A injeção de ESC pelo controle de desktop não abriu
  a pausa nesta inspeção; o teste com Keyboard virtual do Input System passou.
  A validação de teclado físico/foco e gamepad permanece necessária. Play foi
  encerrado após a inspeção.
- Metadados: 71 GUIDs únicos na inspeção, nenhum asset sem `.meta`; nenhum
  `.meta` preexistente modificado. `git diff --check` passou após normalizar espaços
  em valores YAML vazios emitidos pela Unity.
- Build Windows x64 Development **executado com sucesso, 0 erros e 0 avisos**,
  registrado em `Logs/SandboxBuildResult.txt`. Saída em
  `Builds/Sandbox/JacqGame.exe`. Executável aberto: menu, HUD, geometria e início
  por clique renderizados; foi encerrado após essa verificação. Nenhuma exceção
  C# encontrada no Player.log inspecionado. Houve diagnóstico do driver DX12
  `failed to query info queue interface (0x80004002)`, sem impedir a renderização.
  A injeção de ESC por desktop também não confirmou pausa no executável; não foi
  declarada validação de teclado físico. O ciclo completo fora do Editor, áudio
  ouvido, gamepad físico e comparação entre taxas de frames ainda são pendentes.
- A Unity reserializou assets de URP/volume e PlayerSettings durante o build;
  esses efeitos automáticos foram restaurados aos arquivos originais. Nenhuma
  configuração de renderização ou dependência faz parte do diff final.
- Transição/recarga da Sandbox foi exercitada pelos testes. Progressão entre
  múltiplas fases distintas permanece sem teste, pois as fases não foram criadas.

O resultado histórico de sete testes abaixo refere-se à etapa anterior.
A tentativa batch saiu com código 1 antes de compilar; a instância existente foi
identificada pela UI e usada para gerar/salvar a Sandbox. Nenhum lock foi apagado
e o Editor do usuário permaneceu aberto.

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
