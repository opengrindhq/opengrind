## Pattern

Count what has to move, not the moves themselves. The total is fixed, and each step only shifts one unit.

## Key insight

Every box above the final number has to give away its excess, and a single move can lower only one box. So the number of moves is the total excess above the final number. There is no need to simulate the moves.

## Questions that lead there

1. What number must every box end on? How can you tell from the starting row?
2. Which boxes lose units, and which gain them?
3. Can one move lower two boxes at once?
4. So how many moves does each box above the final number need?
5. What does adding those up give you for five boxes?
6. Can you write that total as a formula instead of a loop?

## Traps

- **Squaring half of the row length.** Ask what happens to that square when the row length is odd. Let them run `seven-boxes`.

## Prerequisites

- Integer arithmetic, including rounding down.
- Telling apart a total that stays the same from a count of steps that changes.
