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

7. **O prédio:** Carol mora no 7º andar. Acordada, a porta dos fundos (a porta de serviço) pode ser aberta por ela e leva ao corredor do prédio; o elevador desce ao estacionamento, onde a moto está na vaga dela. No pesadelo, a mesma porta dá para o breu.
   - Etapas: (a) corredor do 7º andar; (b) elevador, que não se move de verdade: a porta fecha, o visor conta de 7 ao subsolo e abre no estacionamento; (c) estacionamento, vaga e moto.

8. **Os andares:** o prédio tem 7 andares, mais o térreo (L, área de lazer) e o estacionamento (G). Os andares 1 a 6 são corredores iguais, com os números das portas de cada um.
9. **A moto:** ela sobe (com as mãos no guidão à vista), sai pelo portão e anda pela rua da cidade.
10. **A estrada:** no fim da rua a tela escurece e ela reaparece numa estrada com floresta dos dois lados, a caminho da cabana (cerca de 1,3 km, com espaço para diálogos).
11. **O posto:** no trecho reto a moto entra na reserva e anda devagar. Ela a leva até a bomba (só abastece com a moto perto), abastece e entra na loja para pagar. O balcão está vazio; quando ela desvia os olhos, um atendente estranho aparece. Ele diz que a gasolina já foi paga por ela, "da última vez", e a chama pelo nome. As luzes apagam, ele some e deixa a chave da cabana. Só então a moto volta a andar.
12. **A cabana:** a estrada acaba e ela desliga a moto. Segue por uma trilha com a lanterna do celular, abre a porta com a chave e entra. A porta bate, a lareira acende sozinha, a voz chama "Carol..." e tudo apaga ("Continua...").
13. **Depois:** o que acontece dentro da cabana, modelo definitivo do atendente e diálogos na viagem.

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
- Ambientes: exterior da cabana, apartamento no 7º andar (quarto, corredor, banheiro, cozinha e sala), corredor do prédio, elevador, estacionamento e o breu que aparece no pesadelo.
- Um controlador do jogador, com a entrada separada do movimento (para o toque no celular depois).
- Uma interface única para objetos interativos.
- Um controlador de cena que avança os passos do roteiro em ordem.
- Sem back end e sem save nesta cena.

## Tarefas
1. Projeto Unity e controlador em primeira pessoa (R1).
2. Interação com objetos (R2).
3. Blocagem dos ambientes com formas simples.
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
