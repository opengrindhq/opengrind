## Pattern

One pass over the positions, with one remainder for each, and a running total.

## Key insight

A position is special exactly when the length divided by it leaves a remainder of 0. One division answers that, so there is no need to cut the list into groups. The value never decides anything.

## Questions that lead there

1. Show `question`. Which positions divide the length here? Which values do they hold?
2. How could you check a position using only boxes and groups? Show `groups`, then step through it.
3. What do you see at the end of the row when a position is not special?
4. Which two positions are special in every list, and why?
5. Cutting the list again for each position is slow. What one number tells you how many boxes are left over?
6. The list is stored from index 0. Where is the value at position 1?
7. Show `one-remainder`, then step through it. What happens to the total at position 3, and why?
8. If 2 divides 12, which other position do you get for free? How far would you then have to look?
9. Show `counted-twice`, then step through it. Which position is its own partner, and what should the code check?

## Traps

- **Adding a position that is its own partner twice.** Ask: "What is the partner of 2 when the length is 4?" Let them run `square-four`.
- **Using the position as the index.** Ask where the value at position 1 is stored. Let them run `example-1`.
- **Leaving out the length itself.** Ask whether 5 divides 5. Let them run `last-only-five`.
- **Squaring the position, not the value.** Ask what is being squared at position 3. Let them run `example-1`.

## Prerequisites

- Remainders, and what it means for one number to divide another evenly.
- Positions counted from 1, when the list is stored from index 0.
- A single loop with a running total.
