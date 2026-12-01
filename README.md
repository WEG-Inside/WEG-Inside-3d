# WEG Inside 2.0 — Por dentro das máquinas

Visualizador 3D interativo para uma demonstração educativa no Centro WEG. Explore a montagem, as peças internas e a ventilação de três motores de indução trifásicos. O seletor do cabeçalho alterna entre WEG W22, WEG W50 e WEG W60 IC611 na mesma cena. O W22 é selecionado ao iniciar.

O W50 representa uma montagem horizontal B3D com refrigeração IC411. O W60 representa uma montagem horizontal IC611 com trocador de calor ar-ar. Os três modelos têm finalidade didática e usam proporções e velocidades ilustrativas. [Referências e configurações](Docs/REFERENCIAS_MODELOS.md)

## Executar no Unity

1. Abra esta pasta pelo Unity Hub com **Unity 6000.6.8f1**.
2. Abra a cena [MotorExperience](Assets/Scenes/MotorExperience.unity).
3. Pressione **Play** e use o mouse e o teclado na aba **Game**.

A cena utiliza cinco objetos de nível raiz em Edit Mode. `Motor_W22` é a instância do prefab inicial, **Estúdio industrial** contém o piso e as três luzes, **Câmera orbital** enquadra o motor ativo, **Controles da experiência** gerencia o catálogo e os estados, e **Interface WEG Inside** contém o UI Document.

## Controles

| Interação | Ação |
| --- | --- |
| **Seletor no cabeçalho** | Trocar o motor e exibir o escolhido montado, com os controles reinicializados |
| Arrastar com botão esquerdo sobre o fundo | Orbitar o motor |
| Roda do mouse | Aproximar ou afastar |
| Arrastar com botão direito na área 3D | Deslocar o enquadramento |
| Clicar na peça ou em um item de **Componentes** | Selecionar e ler as informações da peça |
| **Focalizar componente** ou **Isolar componente** | Aproximar a câmera da peça ou exibir somente a peça selecionada |
| **Separar peças**, **Remontar motor** ou deslizador | Animar a montagem ou escolher um ponto entre 0% e 100% |
| **Modo raio-X** | Ajustar a transparência. **Ocultar carcaça** mostra as peças internas sem as superfícies externas. **Expor rotor** libera a visão bloqueada pelo estator |
| **Iniciar motor**, **Pausar motor** ou **Reiniciar simulação** | Controlar a rotação sincronizada do motor montado. Reiniciar pausa e retorna ao ângulo inicial |
| **R** / **Esc** | Restaurar a câmera / limpar a seleção |
| **Restaurar visualização** | Parar a simulação, remontar o motor ativo, limpar a seleção e retornar à vista inicial dele |

## Estrutura

| Caminho | Conteúdo |
| --- | --- |
| `Assets/Scenes` | Cena da experiência |
| `Assets/Prefabs` | `Motor_W22.prefab`, `Motor_W50.prefab` e `Motor_W60_IC611.prefab` |
| `Assets/Data/MotorCatalog` | Catálogo, definições, configurações por motor e dados educativos dos novos modelos |
| `Assets/Meshes`, `Assets/Materials`, `Assets/Data` | Malhas persistentes, materiais URP e dados educativos por peça |
| `Assets/Scripts/{Core,Camera,Motor,Interaction,UI}` | Estados, entrada, animações procedurais, seleção e interface |
| `Assets/Scripts/Editor` | Geração do modelo, materiais e cena pelo menu **WEG Inside → Gerar cena e motor** |
| `Assets/UI` | Layout UXML, tema e estilos USS, painel responsivo |
| `Assets/Tests` | Testes de Edit Mode e Play Mode com Unity Test Framework |
| `Docs` | Mapeamento técnico, controles implementados e evidências dos testes |

O projeto usa C#, URP 17.6, Input System 1.20.1, UI Toolkit e Unity Test Framework. A cena, os prefabs e as malhas já estão salvos como assets. Com `MotorExperience` aberta e salva, **WEG Inside → Gerar modelos e catálogo 2.0** atualiza os assets gerados do W50 e W60. Para adicionar um motor manualmente, crie uma definição, referencie seu prefab com componentes `MotorPart` e inclua a definição na lista do catálogo.

## Gerar o executável Windows

1. Confira no Unity Hub se o Editor tem suporte a **Windows Build Support**.
2. No Unity, abra **File → Build Profiles** e selecione **Windows** com arquitetura **Intel 64-bit**.
3. Na lista de cenas do perfil, mantenha `Assets/Scenes/MotorExperience.unity` habilitada como primeira cena. Para distribuir apenas a experiência, limite a lista a essa cena.
4. Clique em **Build**, escolha uma pasta fora de `Assets` e aguarde a geração.
5. Abra o `.exe` na máquina Windows. Para copiar a entrega, mantenha o executável e os arquivos e diretórios auxiliares da build juntos.

## Limitações

- A rotação é cinemática e a velocidade é apresentada como percentual ilustrativo.
- Dimensões, folgas e acabamentos atendem à explicação visual. Ensaios de desempenho do motor, cálculo eletromagnético e dimensionamento mecânico estão fora do escopo.
- O estator opaco encobre o rotor na montagem. Use **Expor rotor**, a desmontagem ou o isolamento para vê-lo.
- A interface foi projetada para janelas de desktop. A proposta mobile em realidade aumentada pertence ao protótipo visual separado no Figma.

[Mapeamento técnico](Docs/MAPEAMENTO_TECNICO.md) · [Segurança e conformidade](Docs/SEGURANCA_CONFORMIDADE.md) · [Testes da versão 2.0 e capturas](Docs/RELATORIO_TESTES_V2.md) · [Testes anteriores](Docs/TESTES.md)
