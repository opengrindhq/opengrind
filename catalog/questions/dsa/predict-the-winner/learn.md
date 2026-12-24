## Pattern

Game DP: a two-player game where one number is stored for each position, the best lead of the player to move. Here a position is a stretch of the row, so it is also interval DP.

## Key insight

After you take an end, the other player faces the same game on the rest, and moves first there. So your lead is the number you take minus their best lead on the rest. Take the better of the two ends, and work out each stretch only once, short ones first.

## Questions that lead there

1. Show `question`. Which numbers can the first player take now?
2. Would you always take the larger end? Show `larger-end`, then step through it. Who opened up the 12?
3. So what must a turn be judged by, besides the number it takes?
4. Call your points minus the other player's your lead. With one number left in the row, what is the lead of the player to move?
5. You take 3, and on the rest the other player can lead by 2. What is your lead? What if their best lead is −3?
6. How do you find the best lead on a row when you don't know which end is right? Show `every-game`, then step through it.
7. Which box came up twice? Did how the game got there change its lead?
8. How many different stretches does a row of 20 numbers have?
9. Which leads must be ready before a stretch of three can be worked out? Show `leads`, then step through it.
10. The whole row's lead is known. When does the first player win?

## Traps

- **Taking the larger end each turn.** Ask what it opens up for the other player. Let them run `greedy-trap`.
- **Adding instead of subtracting.** Ask whose lead is stored for the rest, and who moves first there. Let them run `example-1`.
- **Losing ties.** Ask what the statement says when the scores are equal. Let them run `tie-trap`.
- **Filling one row from right to left.** Ask which stretch `best[left + 1]` stands for at that moment. Let them run `greedy-trap`.

## Prerequisites

- Recursion on a part of a list, given by its first and last position.
- Storing the answers of smaller questions and building on them.
- Subtracting a negative number.
