# 🎯 Alvo de Alijamento & Melhoria de Câmera FPV

Este projeto foi desenvolvido para a **Competição Catarinense de Drones**, mais especificamente para a prova de **alijamento de carga**.

Consiste em um sistema de alvo virtual dinâmico e ajustável, que se comunica em tempo real com a câmera do drone. O objetivo é fornecer uma referência visual precisa durante a fase de voo, permitindo que o piloto ou o sistema autônomo realize a liberação da carga com maior precisão e confiabilidade.

Este projeto também contém a leitura da **telemetria em tempo real por HUDs** no aplicativo. Essa função não é necessária para o funcionamento do sistema, utilize-a apenas se quiser exibir mais informações do drone na tela.

---

# 📖 Manual de Instruções

## 1. Como usar o aplicativo com a telemetria (Opcional)

> **Atenção:** Esta etapa é necessária **apenas** se você quiser conectar a telemetria do drone ao aplicativo.

1. Abra o aplicativo **Mission Planner** e conecte a sua telemetria.
2. Com a telemetria ligada, abra a sua IDE que rode Python (ou o terminal) e execute o código `mavlink_to_json_udp.py`, localizado na pasta `telemetry-python`:
   - Comando: `python telemetry-python/mavlink_to_json_udp.py`

---

## 2. Como usar o aplicativo (Sem telemetria)

> **Se você não tiver telemetria no drone, o manual começa a partir daqui.**

1. Clique para abrir o aplicativo **Alvo de Alijamento**.
2. Ao iniciar, o vídeo estará na primeira câmera (geralmente a câmera do seu notebook).
3. Caso haja mais de uma câmera conectada ao seu computador (como a câmera do drone), pressione a tecla **`2`** para acessar a segunda câmera.

### Controles da Cruzeta

A cruzeta iniciará no centro da tela do seu computador. Utilize as teclas abaixo para movimentá-la e configurá-la:

| Tecla | Função |
| :--- | :--- |
| **`W`** | Move a cruzeta para **cima** |
| **`A`** | Move a cruzeta para a **esquerda** |
| **`S`** | Move a cruzeta para **baixo** |
| **`D`** | Move a cruzeta para a **direita** |
| **`Enter`** | Faz a cruzeta voltar à **posição inicial** |
| **`P`** | Fixa a posição atual como a **nova posição inicial** do aplicativo |
| **`0`** | Volta para a **posição inicial padrão** do aplicativo |


### Solução de problema com a câmera

* **Bug da câmera desaparecer:** Caso a imagem da câmera suma, pressione novamente o número correspondente à câmera configurada (por exemplo, **`1`** ou **`2`**) para que ela reapareça.

---

## 3. Como usar para melhoria da câmera FPV

No início, a tela contará com a cruzeta funcionando exatamente como descrito nas etapas anteriores.

Para abrir ou fechar os painéis de melhorias da câmera, pressione a tecla **`Tab`** no seu teclado.

### Recursos disponíveis por enquanto

| Controle | Como usar |
| :--- | :--- |
| **Zoom** | Pressione a tecla **`Z`** (`1x` → `2x` → `4x`, acompanhando o ponteiro do mouse) |
| **Brilho** | Ajuste pelo **slider** no painel |
| **Contraste** | Ajuste pelo **slider** no painel |
| **Gama** | Ajuste pelo **slider** no painel |
| **Nitidez** | Ajuste pelo **slider** no painel |
| **Sombras** | Ajuste pelo **slider** no painel |
| **Realces** | Ajuste pelo **slider** no painel |
| **Saturação** | Ajuste pelo **scroll do mouse** |
| **Reset** | Botão **`RESET`** no painel para restaurar todos os ajustes ao padrão |

> Os ajustes feitos nos sliders e na saturação são salvos automaticamente para o próximo uso.
