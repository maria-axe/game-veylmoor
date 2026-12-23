# Cena 1: o pesadelo (spec aprovada em 2026-12-23)

Protagonista: Carol. Primeira pessoa. Duração alvo: 4 a 6 minutos.
Ela não entende o pesadelo a princípio.

## Roteiro
1. **Pesadelo:** diante de uma cabana estranha, a porta se abre; ela caminha até lá, algo chama de dentro.
2. **Despertar:** acorda assustada no quarto escuro, senta na cama e suspira e diz "Okay... it was just a nightmare. God, I need a glass of water." (legendas: "Ah... foi só um pesadelo." e "Meu Deus, preciso de um copo d'água."); levanta e liga o abajur.
3. **Cozinha:** vai tomar um copo de água.
4. **A voz:** baixinho, como no pesadelo: "Carol...".
5. **Segundo despertar:** era outro pesadelo; acorda de novo na cama.
6. **Final:** ao ligar o abajur, há um copo de água pela metade na mesa de cabeceira.

## Requisitos e critérios de aceite
| ID | Requisito | Aceite |
|---|---|---|
| R1 | Andar e olhar em primeira pessoa | Funciona com teclado e mouse; não atravessa paredes nem móveis |
| R2 | Interagir com objetos | Um indicador aparece ao mirar em abajur, porta, copo ou torneira |
| R3 | Pesadelo na cabana | A porta abre sozinha; não dá para voltar; ao chegar na soleira, corta para o quarto |
| R4 | Despertar e abajur | Começa escuro, com respiração ofegante; o abajur acende ao interagir |
| R5 | Água na cozinha | Pegar o copo, encher e beber, nessa ordem |
| R6 | A voz | Toca depois de beber, com som vindo de uma direção, e tem legenda |
| R7 | Segundo despertar | Volta à cama e, com o abajur aceso, o copo está na mesa |
| R8 | Legendas | Toda fala tem legenda em português |

## Desenho técnico
- Três ambientes: exterior da cabana, quarto e corredor, cozinha.
- Um controlador do jogador, com a entrada separada do movimento (para o toque no celular depois).
- Uma interface única para objetos interativos.
- Um controlador de cena que avança os passos do roteiro em ordem.
- Sem back end e sem save nesta cena.

## Tarefas
1. Projeto Unity e controlador em primeira pessoa (R1).
2. Interação com objetos (R2).
3. Blocagem dos três ambientes com formas simples.
4. Sequência do roteiro, do pesadelo ao fim (R3 a R7).
5. Áudio, voz e legendas (R6, R8).
6. Arte, luz e acabamento.

## Fora desta cena
Inimigos, inventário, combate, menu completo, versão de celular.

## Em aberto
- História a aprimorar depois.
- No pesadelo, o jogador controla a caminhada: sim.
- Demais falas de Carol.

## Decisões
- Vozes em inglês, legendas em português.
