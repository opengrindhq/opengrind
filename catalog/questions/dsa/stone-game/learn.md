## Pattern

A two-player game on a row, where each turn takes from an end. Solve every stretch from short to long, then look for a plan one player can always force.

## Key insight

With an even number of piles, the first player can collect every pile at the even positions, or every pile at the odd positions. The total is odd, so one of the two groups holds more than half the stones.

## Questions that lead there

1. Show `question`. Which piles can the first player take now, and which can't be reached yet?
2. What would you try first? Taking the larger end is the usual guess. Show `larger-end` and step through it. Which turn lost the game, and what did it uncover?
3. After a few turns, what shape is the row that's left? Does it matter how the players got there?
4. For one stretch, what single number would tell the player to move how good it is?
5. You take an end pile, and the other player moves first on the rest. What is that choice worth to you?
6. Show `margins` and step through it. Which two cells does each new cell read, and why are they already filled? What does the cell below zero mean?
7. The question asks only who wins. In a row of four, look at the positions of the two ends. Now take one end. What do the new ends have in common?
8. Show `two-groups` one row at a time. What must the second player take? What does each reply uncover?
9. Which group should the first player pick, and why can't the groups tie? What does that say about the answer for every allowed row?

## Traps

- **Taking the larger end each turn.** Ask: "What does the other player get once that pile is gone?" Let them run `trap-greedy-ends`.
- **Always counting the even positions.** Ask: "What if the first player starts from the right end instead?" Let them run `odd-group-heavier`.
- **Adding the other player's margin instead of subtracting it.** The first player still comes out ahead, so no test here fails. Ask them to work out the margin of 5, 9, 3 by hand: it should be −1.
- **Writing `return true` with no reason.** It passes. Ask what would change with an odd number of piles.

## Prerequisites

- Arrays and sums.
- Filling a two-dimensional table from smaller answers.
- Thinking a game through one turn at a time.
