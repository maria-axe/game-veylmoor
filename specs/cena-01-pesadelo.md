# Cena 1: o pesadelo (spec aprovada em 2026-12-23)

Protagonista: Carol. Primeira pessoa. Duração alvo: 4 a 6 minutos.
Ela não entende o pesadelo a princípio.

## Roteiro
1. **Pesadelo:** diante de uma cabana estranha, a porta se abre; ela caminha até lá, algo chama de dentro.
2. **Despertar:** acorda assustada no quarto escuro, senta na cama e suspira e diz "Okay... it was just a nightmare. God, I need a glass of water." (legendas: "Ah... foi só um pesadelo." e "Meu Deus, preciso de um copo d'água."); levanta e liga o abajur.
3. **Cozinha:** vai tomar um copo de água.
4. **A voz:** enquanto ela bebe, a porta dos fundos, que estava trancada, se abre sozinha com um estalo e um rangido. Quando ela olha, uma voz sussurra lá de fora: "Carol..." Ela reage: "What... what is going on?" (legenda: "O que está acontecendo?"). A voz volta: "Come back to the cabin." (legenda: "Volte para a cabana..."). Ela pergunta: "Hello?... Is someone there?" (legenda: "Tem alguém aí?"). É o elo com o pesadelo da abertura.
5. **As mãos e o segundo despertar:** quando ela se aproxima da porta, duas mãos secas como galhos, de garras negras, saem do breu e tentam agarrá-la; ela só grita, sem palavras; ela é puxada e acorda na cama. Ainda era o pesadelo.
6. **Final:** ela acende o abajur e há um copo de água pela metade na mesa de cabeceira.

## Requisitos e critérios de aceite
| ID | Requisito | Aceite |
|---|---|---|
| R1 | Andar e olhar em primeira pessoa | Funciona com teclado e mouse; não atravessa paredes nem móveis |
| R2 | Interagir com objetos | Um indicador aparece ao mirar em abajur, porta, copo ou torneira |
| R3 | Pesadelo na cabana | A porta abre sozinha; não dá para voltar; ao chegar na soleira, corta para o quarto |
| R4 | Despertar e abajur | Começa escuro, com respiração ofegante; o abajur acende ao interagir |
| R5 | Água na cozinha | Pegar o copo, encher e beber, nessa ordem |
| R6 | A voz | A porta abre enquanto ela bebe; o chamado vem de uma direção; todas as falas têm legenda |
| R7 | Segundo despertar | Ao chegar perto da porta as mãos a agarram; volta à cama e, com o abajur aceso, o copo está na mesa |
| R8 | Legendas | Toda fala tem legenda em português |

## Desenho técnico
- Três ambientes: exterior da cabana, casa (quarto, corredor, banheiro, cozinha e sala) e o breu atrás da porta dos fundos.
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
