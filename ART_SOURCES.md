# Origem dos sprites da vila

## Jinshi — extração da ficha local (12/12/2026)

Fonte fornecida no projeto: `JacqGame/Assets/Sprites/Art/WhatsApp Image 2026-12-08 at 22.30.46.jpeg`
(1536×1024), preservada. `CampaignBuilder` reutiliza `PlayerPoseBuilder.Extract`
para gerar `JinshiPlayerPoses/Jinshi_{Idle,Walk,Run,Jump,Hurt}.png`, sem IA ou
redesenho dos pixels. Recortes (X,Y a partir do topo, largura,altura):
Idle (448,198,155,226), Walk (660,201,155,223), Run (858,200,186,224),
Jump (1082,181,178,211), Hurt (1296,207,185,221).
Removidos fundo exterior, sombra e elementos desconectados. Canvas transparente
256×256, pés na linha 16, PPU128, Point, sem compressão/mipmaps.

## Objetos da vila

Gerados em 12/12/2026 com a skill imagegen e a ferramenta built-in `image_gen` (sem CLI/API externa configurada pelo projeto). Não foram importadas dependências Unity. Os PNGs originais da personagem e do fundo não foram editados.

Assets finais: `JacqGame/Assets/Sprites/Art/VillageProps/`. Fontes geradas e maiores: `JacqGame/Logs/VillageArtSources/` (ignoradas pelo Git). O builder só precisa dessas fontes ao gerar PNGs que ainda não existem; os assets finais já estão no projeto.

Tratamento: recorte da região opaca, descarte do halo semitransparente (alpha < 220), redução por vizinho mais próximo, alpha binário e margem transparente de 2 pixels. Maior lado: 64 pixels para itens, 96 para lanterna e 256 para plataforma. Importação Sprite Single, Point, sem compressão/mipmaps, PPU 64. Ajuste de tamanho no filho visual sem escalar colliders.

Prompt compartilhado:

> Game asset, original pixel art for a cozy imperial East Asian village 2D platformer, cohesive with dark outlines and limited jade/burgundy/cream/gold palette. Single isolated object on real transparent alpha background. Crisp chunky pixel clusters like a 32-64px SNES sprite scaled with nearest neighbour, no antialiasing or smooth gradients, no text, no ground shadow, no surrounding scenery. Centered object with ample transparent padding, entire object visible. This is one sprite asset, not a sheet.

Complemento de cada chamada:

- **Chocolate**: One small partially unwrapped chocolate bar, 2x3 brown cocoa squares, cream paper and muted burgundy wrapper folded at bottom, warm gold edge, no writing. Game health pickup.

- **Herb**: One compact bunch of medicinal herbs, three broad jade-green leaves and a small pale cream blossom, tied stems with dark red cord. Game score pickup.

- **EnergyVial**: One small round fantasy apothecary glass vial with glowing violet fictitious potion, cork stopper, little gold neck ring, bright glass highlights. Clearly fantastical stylized energy pickup, no labels or skull.

- **Lantern**: One freestanding East Asian lantern on a short dark carved wooden post and square stone foot, red and warm gold glowing paper lamp, compact gently curved black roof. Side view checkpoint marker with flat base, no hanging chain.

- **Platform**: One wide horizontal rectangular imperial village wooden platform block, strict flat walkable top, warm brown planks with worn golden trim, dark burgundy side supports, small jade decorative corner brackets. Orthographic SIDE VIEW rectangle 4:1 width to height. No legs extending down, no perspective/isometric view. Reusable platform skin.

