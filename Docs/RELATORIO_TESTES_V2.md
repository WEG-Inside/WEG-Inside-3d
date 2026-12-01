# Relatório de testes do WEG Inside 2.0

Validação em 01/12/2026, no Unity 6000.6.8f1, URP 17.6.0 com o asset `PC_RPAsset`, Input System 1.20.1 e UI Toolkit. As suítes, a inspeção em Play Mode e as capturas foram executadas pelo Unity MCP.

## Estado inicial e regressão do W22

Antes da edição, o Unity MCP confirmou `MotorExperience` como cena ativa e salva. As cinco raízes continham o W22, a câmera orbital, o estúdio, a interface e os controladores de estado. O prefab continha 11 peças com `MotorPart`, dados educativos, malhas e colisores próprios. A cena referenciava diretamente a raiz do W22. O painel de introdução e o cabeçalho também continham textos fixos da linha W22. Seleção, foco, materiais de destaque, desmontagem, isolamento, raio-X e rotação já operavam sobre a lista de peças.

O histórico fornecido registra 15 casos aprovados, dois parciais e um sem execução. A linha de base de 01/12 executou os 11 testes automatizados disponíveis. Os quatro testes Edit Mode e seis dos sete testes Play Mode passaram. `MouseAndKeyboardDriveTheSceneAndUi` falhou na seleção do eixo no teste com mouse virtual. A captura anterior e o hash Git do prefab foram registrados antes da alteração. `Motor_W22.prefab` tem hash `14178e7d499fa56597faccfc993338fa8b6b182f`.

Após a reabertura do Unity e com a aba Game em foco, os 19 testes passaram, com 7 em Edit Mode e 12 em Play Mode. O teste de entrada virtual agora confirma o raycast e envia o movimento do mouse separadamente antes do clique no eixo. Uma execução com a aba Game sem foco ainda falhou ao clicar virtualmente na lista. A execução com foco confirmou rotação, zoom, deslocamento, seleção no modelo e na lista e atalhos por teclado. O protótipo Figma citado no histórico seguiu fora da revisão. A comparação visual disponível é entre as capturas da cena Unity antes e depois.

- [Interface original](Evidencias/Catalogo-V2/00-w22-antes.png)
- [W22 montado na versão 2.0](Evidencias/Catalogo-V2/01-w22-montado.png)

## Casos CT19 a CT42

Os resultados esperados foram observados nas condições de teste abaixo. O Console final do Unity registrou zero erros e zero avisos, com a cena salva e fora do Play Mode.

| Caso | Verificação | Evidência |
| --- | --- | --- |
| CT19 | W22 inicial | `HeaderSelectsAllModelsAndRebuildsInformation` |
| CT20 | Selecionar W50 no cabeçalho | `HeaderSelectsAllModelsAndRebuildsInformation` e captura 02 |
| CT21 | Selecionar W60 no cabeçalho | `HeaderSelectsAllModelsAndRebuildsInformation` e captura 05 |
| CT22 | Retornar ao W22 original | `HeaderSelectsAllModelsAndRebuildsInformation` confirma a mesma instância da carcaça original |
| CT23 | Seis trocas consecutivas | `RepeatedSwitchesCancelModesAndRemoveOldParts` confirma que só as peças do motor ativo estão ativas |
| CT24 | Lista correspondente ao motor | `HeaderSelectsAllModelsAndRebuildsInformation` verifica inclusão e remoção de itens |
| CT25 | Seleção e informações | `HeaderSelectsAllModelsAndRebuildsInformation` para o defletor e `XRayAndExchangerIsolationPreserveOriginalMaterials` para os tubos |
| CT26 | Desmontar W50 | `BothModelsRotateExplodeReassembleAndRestore` e captura 03 |
| CT27 | Desmontar W60 | `BothModelsRotateExplodeReassembleAndRestore` verifica o deslocamento vertical de 2,85 unidades Unity da cobertura e captura 06 |
| CT28 | Remontar os dois novos motores | `BothModelsRotateExplodeReassembleAndRestore` compara a posição de cada peça com a posição montada original |
| CT29 | Raio-X | `XRayAndExchangerIsolationPreserveOriginalMaterials` e capturas 04 e 07 |
| CT30 | Trocador do W60 isolado | `XRayAndExchangerIsolationPreserveOriginalMaterials` verifica a cobertura, tubos, entrada e saída, com isolamento individual dos tubos. Captura 08 |
| CT31 | Simular W50 | `BothModelsRotateExplodeReassembleAndRestore` confirma rotação de rotor, eixo e ventilador externo |
| CT32 | Simular W60 | `BothModelsRotateExplodeReassembleAndRestore` confirma rotação de rotor, eixo e ventiladores interno e externo |
| CT33 | Trocar em funcionamento | `RepeatedSwitchesCancelModesAndRemoveOldParts` confirma pausa e ângulo reinicializado no equipamento carregado |
| CT34 | Trocar durante a desmontagem | `RepeatedSwitchesCancelModesAndRemoveOldParts` confirma estado montado e posições iniciais |
| CT35 | Trocar durante o raio-X | `RepeatedSwitchesCancelModesAndRemoveOldParts` verifica o reset do estado e visibilidade geral |
| CT36 | Trocar com peça isolada | `RepeatedSwitchesCancelModesAndRemoveOldParts` confirma a visibilidade do novo conjunto |
| CT37 | Restaurar o motor ativo | `BothModelsRotateExplodeReassembleAndRestore` confirma a mesma definição ativa |
| CT38 | Medir desempenho dos três motores | Amostras no Game View abaixo |
| CT39 | Comparar a interface anterior e atual | Capturas 00, 01 e 09. Comparação por pixel descrita abaixo |
| CT40 | Comparar a aparência com os catálogos | Revisão das capturas 02 a 08 com os catálogos, cortes e desenhos dimensionais |
| CT41 | Rejeitar entradas inválidas | `InvalidIdentifiersAndNonFiniteControlsDoNotChangeTheModel` cobre ID nulo, vazio, caixa incorreta, desconhecido, NaN e infinitos. Uma definição temporária com prefab sem peças também foi recusada e o W22 permaneceu ativo |
| CT42 | Persistir os assets | `MotorRegistrationsResolveIndependentPersistentParts` verifica os três prefabs, malhas, materiais, dados e colisores persistentes |

O Unity foi fechado e aberto novamente antes da execução conjunta final. A cena carregou com as mesmas cinco raízes. Os três prefabs foram encontrados, com 11, 19 e 22 peças interativas, respectivamente. O hash do W22 permaneceu igual ao da linha de base.

## Desempenho em Play Mode

Game View de 2560 × 1440, Windows 11, Intel Core i5-14500 e NVIDIA T400 4 GB, com VSync desativado e `Application.targetFrameRate = -1`. Em cada estado, foram descartados 35 quadros de aquecimento e medidos 120 quadros consecutivos com `Time.unscaledDeltaTime`. Os triângulos representam as malhas renderizadas, sem contar os colisores.

| Motor | Triângulos | Malhas | FPS médio montado | P95 montado | FPS médio em raio-X e simulação | P95 em raio-X e simulação |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| W22 | 133.514 | 47 | 69,25 | 15,49 ms | 63,52 | 16,77 ms |
| W50 | 81.656 | 44 | 65,04 | 16,36 ms | 63,55 | 16,68 ms |
| W60 IC611 | 96.072 | 51 | 68,62 | 15,61 ms | 63,63 | 16,66 ms |

As amostras superaram a meta de 60 FPS médios nos dois estados. O benchmark foi feito no Editor, na máquina de desenvolvimento, e cobre apenas as condições registradas acima.

## Revisão visual

Nos PNGs de 1280 × 720 do W22 montado, a comparação por pixel encontrou 806 diferenças no cabeçalho, todas na área do seletor, e uma diferença de um nível RGB em um pixel do rodapé. O motor, o estúdio e os painéis laterais coincidiram na comparação.

No W50, a revisão comparou a tampa dianteira com defletores, a caixa inclinada posicionada conforme a vista B3D, o corpo aletado e a base vazada. No W60, comparou o corpo modular, as tampas laterais, a caixa de ligação, a transição traseira e o módulo superior com saída em perfis inclinados. A revisão levou a fechar os painéis de inspeção no W60 montado, ajustar o espaçamento entre peças desmontadas e enquadrar todo o trocador no isolamento. As diferenças de proporção e detalhe remanescentes correspondem às simplificações descritas no documento de referências. [Referências oficiais e simplificações](REFERENCIAS_MODELOS.md)

O Unity MCP confirmou que os oito vértices dos limites calculados ficaram dentro da área 3D nas vistas explodidas do W50 e do W60 e com o trocador isolado.

## Capturas no Game View

| Motor | Montado | Desmontado | Raio-X | Outro estado |
| --- | --- | --- | --- | --- |
| W22 | [Montado](Evidencias/Catalogo-V2/01-w22-montado.png) | | | [Interface original](Evidencias/Catalogo-V2/00-w22-antes.png) |
| W50 | [Montado](Evidencias/Catalogo-V2/02-w50-montado.png) | [Desmontado](Evidencias/Catalogo-V2/03-w50-desmontado.png) | [Raio-X](Evidencias/Catalogo-V2/04-w50-raio-x.png) | |
| W60 IC611 | [Montado](Evidencias/Catalogo-V2/05-w60-montado.png) | [Desmontado](Evidencias/Catalogo-V2/06-w60-desmontado.png) | [Raio-X](Evidencias/Catalogo-V2/07-w60-raio-x.png) | [Trocador isolado](Evidencias/Catalogo-V2/08-w60-trocador-isolado.png) |

[Seletor aberto com as três opções](Evidencias/Catalogo-V2/09-seletor-aberto.png)
