# Casa de Pedra: tour virtual (Unity)

Tour virtual interativo do pórtico da Casa de Pedra, no PETAR (Vale do Ribeira, SP), a partir de um modelo 3D gerado com nuvem de pontos LIDAR obtida por drone. Projeto da disciplina PSI3502 (Realidade Virtual), Grupo 16.

**Versão para navegador (WebGL):** https://codelarper.itch.io/casadapedra

## Estado atual

- Modelo reduzido para ~247 mil triângulos, com textura 4K (`CasaDePedra_4K.jpg`).
- Cena em URP com luz direcional, neblina exponencial, céu e colisão no modelo.
- Tour com 5 pontos de câmera (`WP_1` a `WP_5`): botões « Anterior » / « Próximo », setas do teclado, barra de espaço e olhar livre com o mouse.
- 5 hotspots com ícone « i » que abrem painel com texto e vídeo.
- Build WebGL testado no navegador.

### Pendências conhecidas

- **Textura:** o visual ainda tem aspecto de reconstrução e ruído. A versão reduzida pode ter perdido detalhe em relação ao modelo original de 8K. Falta comparar lado a lado e, se possível, gerar a textura a partir das fotos originais do drone.
- **Textos dos hotspots:** são genéricos e precisam de revisão pela equipe da pesquisa antes de divulgar (`Assets/Editor/CreateHotspots.cs`).
- **Vídeo:** o arquivo `pesquisa_hidrologica.mp4` não está no repositório (está no `.gitignore`). Coloque o vídeo oficial em `Assets/StreamingAssets/Videos/` com esse nome, ou troque o campo `videoFile` do hotspot.
- **Tour automático:** hoje a navegação é por cliques. Não há sobrevoo automático.
- **Realidade virtual (Quest / Android):** não configurado. Os ícones e painéis usam `OnGUI`, que não aparece em realidade virtual. Para o Quest, é preciso um setup de XR com UI em espaço 3D.

## Requisitos

- Unity **6000.6.4f1** (instalar pelo Unity Hub).
- **Git LFS** (o FBX e a textura estão no LFS).
- Para gerar o build WebGL: módulo **WebGL Build Support** no Unity Hub.

## Como clonar e abrir

```bash
git lfs install
git clone https://github.com/armandoH99/casaDaPedra.git
```

Depois, no Unity Hub, clique em **Add** e escolha a pasta clonada. Abra `Assets/Scenes/CasaDePedra.unity` e aperte **Play**.

Se o modelo aparecer como arquivo de texto ou com erro, rode `git lfs pull` na pasta do projeto.

## Estrutura

```
Assets/
  Models/CasaDePedra_250k.fbx    modelo reduzido (LFS)
  Textures/CasaDePedra_4K.jpg    textura 4K (LFS)
  Scenes/CasaDePedra.unity       cena principal
  Scripts/
    WaypointTour.cs              tour entre pontos de câmera
    HotspotUI.cs                 ícones, painéis e player de vídeo
  Editor/
    CasaDePedraSetup.cs          importação, URP, material, build WebGL
    CreateWaypoints.cs           cria os 5 pontos de câmera
    CreateHotspots.cs            cria os 5 hotspots (textos aqui)
    CaptureCover.cs              gera a imagem de capa do itch.io
  StreamingAssets/Videos/        vídeos dos hotspots (ver LEIA-ME.txt)
```

## Controles

| Ação | Como |
| --- | --- |
| Próximo / anterior ponto | Botões « Próximo » / « Anterior » ou setas direita / esquerda |
| Avançar | Barra de espaço |
| Olhar ao redor | Segure o botão esquerdo do mouse e arraste (com a câmera parada) |
| Ver informações | Clique no ícone « i » |
| Fechar painel | Botão « Fechar » ou Esc |

## Gerar o build WebGL

No Unity: **File > Build Profiles**, selecione **Web** e clique em **Build**. Para publicar no itch.io, envie a pasta gerada compactada em zip, com `index.html` na raiz, e marque **This file will be played in the browser**.

Também é possível gerar pela linha de comando, com o editor fechado:

```bash
/Applications/Unity/Hub/Editor/6000.6.4f1/Unity.app/Contents/MacOS/Unity \
  -batchmode -nographics -projectPath "$(pwd)" \
  -executeMethod CasaDePedraSetup.BuildWebGL -logFile -
```

Obs.: o caminho do executável é o do macOS. Em outros sistemas, ajuste o caminho do Unity.

## Origem dos dados

- Nuvem de pontos LIDAR obtida por drone, cedida para o projeto pelo IGc-USP.
- Malha limpa e convertida para `.obj` no Blender (`CasaDePedra_8K_Limpa`).
- Redução de malha feita no Blender (Decimate, modo Collapse, ratio 0,25), mantendo UV e exportando para FBX.
