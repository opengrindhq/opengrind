## Pattern

A two-player game solved from its end. Each state is the piles left and the limit `M`, and the player to move takes what the other player can't get.

## Key insight

After your turn, the other player plays the same game on what is left. So a turn is worth the stones left, minus the most the other player can get after it. That depends only on where the row now starts and on `M`, so each pair needs solving once.

## Questions that lead there

1. Show `question`. How many piles may Alice take on her first turn, and how many may Bob take after each choice?
2. Is it best to take the most stones you can reach? Show `most-now`, then step through it. What did Alice's extra stone cost her?
3. After your turn, whose turn is it, and what game do they face?
4. If you know how many stones the other player will get from there, how many will you get?
5. Show `every-game` and step through it. At each step, which box does the turn leave, and what is subtracted from what?
6. Which two boxes ask the same question? What has to match for the answers to match?
7. How many different pairs of position and `M` can there be for 100 piles?
8. Which rows can you answer straight away? Show `states` and step through it. Which boxes does the first column read, and why are they already final?
9. In the row for the last three piles, why do the columns differ?

## Traps

- **Taking the most stones now.** Ask: "What can the other player reach after that?" Let them run `greedy-trap`.
- **Leaving M at 1 for the whole game.** Ask: "What does a bigger turn allow later, and for whom?" Let them run `far-ends`.
- **Storing one answer for each position, without M.** Let them run `frozen-trap`, and ask which M each stored answer was for.
- **Setting M to X after a turn.** A small turn must not lower the limit. Let them run `rising-piles`.
- **Adding your next turn's best to what you took.** That skips the other player's turn. Let them run `equal-piles`.
- **Taking more piles than are left.** With one pile, two is within the limit but past the end. Let them run `lone-pile`.

## Prerequisites

- Recursion, and why remembering answers saves work.
- Running totals from the end of an array, to know how many stones are left.
- Filling a grid in an order where every value read is already there.
