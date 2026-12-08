## Pattern

A two-player game where each player takes from the ends of a row, and the question is who ends with more. Look for a structure that one player can always control, rather than simulating every move.

## Key insight

The first player can always take every pile at one set of positions, and the total is odd, so one of those two sets holds more than half the stones. Which set to take depends only on the two totals, not on what the second player does in between.

## Questions that lead there

1. Try two piles, then four. Who wins, and what does each player take?
2. After the first player takes an end, what does the second player see?
3. Which piles can the first player still reach on later turns?
4. If the first player could collect every pile at one set of positions, which set would that be?
5. Why can neither set tie with the other, given the total?
6. What does that say about the answer for every legal row?

## Traps

- **Taking the larger end each turn.** Ask: "What does the other player get to take after you take the 3?" Let them run `trap-greedy-ends`.
- **Committing to the even positions.** Ask: "What if the first player starts from the right end instead?" Let them run `odd-group-heavier`.

## Prerequisites

- Arrays and sums.
- Thinking through a game one move at a time, from the end.
- Interval tables, for the slower approach.
