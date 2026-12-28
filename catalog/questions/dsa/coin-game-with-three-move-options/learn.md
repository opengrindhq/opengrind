## Pattern

A two-player game settled from its smallest position up, where each answer is read from smaller ones. This is dynamic programming over the number of coins.

## Key insight

A pile wins exactly when some move leaves the other player a losing pile. One such move is enough, and a pile loses only when every move that fits fails.

## Questions that lead there

1. Show `question`. Which pile has already lost for the player to move, and why?
2. From 1 coin, what can you take, and what does the other player face?
3. In general, what must a move leave behind for you to win?
4. What if every move leaves the other player a pile they win from?
5. So how could a function judge 4 coins, with takes of 1, 2 and 5? Show `asking`, then step through it. At each step, who wins from what is left, and what does that say about the pile above?
6. Which pile was worked out twice? What happens to that waste with 100 coins?
7. Does it matter how the game reached a pile of 3? So how many different piles are there to judge?
8. In what order can you judge them so that every answer you need is already there? Show `settle`, then step through it. Which cell of the column decides the pile?
9. Why does pile 5 stop early, when pile 7 has to check every move?
10. What goes wrong if you try only `a` and `b`? Show `no-single`, then step through it.
11. How many moves are checked in total, and what does that make the cost?

## Traps

- **Forgetting the single coin.** Only two moves have names, so the third slips away. Ask what a player can do with one coin left. Let them run `one-coin-trap`.
- **Marking the empty pile as a win.** The player to move there has no move and loses. Every other answer is built on it. Let them run `example-1`.
- **Taking more coins than the pile holds.** In Python a negative position reads from the end of the list and gives no error. Let them run `too-big-moves`.
- **Always taking the most coins that fit.** Ask: "What does that take leave for the other player?" Let them run `example-4`.
- **Needing every move to win.** The player chooses the move, so one good one is enough. Let them run `example-3`.
- **Checking only whether the number of coins is odd.** That works when every take is odd, and breaks with an even one. Let them run `example-2`.

## Prerequisites

- Lists and loops.
- A function that calls itself.
- Reusing an answer already worked out for a smaller input.
