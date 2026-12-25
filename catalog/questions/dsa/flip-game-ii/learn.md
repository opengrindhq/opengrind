## Pattern

A game that splits into separate parts. Give each part a score, then combine the scores.

## Key insight

No flip crosses a minus, so each block of pluses is a game of its own. A block's score is the smallest number none of its flips reaches. The first player wins when the XOR of all the scores is not 0.

## Questions that lead there

1. Show `question`. When has a player lost?
2. From any other position, how do you tell whether the player to move wins? Show `every-game`, then step through it.
3. Which positions does that search play out more than once? Show `remember`, then step through it.
4. How many positions are left for 60 pluses?
5. After a flip, can a move on one side of the new minuses change the other side?
6. So what does a block of pluses need, apart from its length, to be judged?
7. A flip leaves two shorter blocks with known scores. How would you score the longer block from them? Show `every-split`, then step through it.
8. Two blocks have the same score. What can the second player do each time the first player flips? Show `combine`, then step through it.
9. If the total is not 0, what should the first player aim to leave?

## Traps

- **Counting the pairs at the start.** Three pluses have two pairs, but one flip ends the game. Let them run `edge-three-pluses`.
- **Looking one move ahead.** A win may need several flips. Let them run `edge-seven-pluses`.
- **Adding the scores.** Two equal blocks must cancel, and a sum never does. Let them run `edge-two-equal-blocks`.
- **Taking one more than the largest score reached.** Five pluses reach only 1, so the smallest number missed is 0. Let them run `edge-five-pluses`.
- **Getting the split wrong.** A flip uses two pluses, so a block of n leaves i and n minus 2 minus i. Ask what is left of a block of two. Let them run `edge-five-pluses`.

## Prerequisites

- Recursion, and trying every line of play in a small game.
- XOR of two whole numbers, and why a number XOR itself is 0.
