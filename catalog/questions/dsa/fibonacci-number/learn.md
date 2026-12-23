## Pattern

Build each value from the values just before it, in order, and keep only what the next one needs. This is dynamic programming along a line.

## Key insight

Each value needs only the two before it. Start from the two known values and move up, holding just those two, and every value is worked out once.

## Questions that lead there

1. Show `question`. What goes in box 2? Which boxes did you read to fill it?
2. If a function had to find the value at position 4, what would it need first? Where could it stop asking?
3. Show `calls`, then step through it. Which two values does each sum add? Which position is worked out twice?
4. What would that do to the work at position 30? What was thrown away that we could have used?
5. Which two values do you know before doing any work? What can you work out from them?
6. Show `keep-two`, then step through it. Which two boxes does each new box read? Why can the older one be crossed out?
7. After `n` steps, which of the two values stands on position `n`? Why has the other gone further?
8. When both names move up one box, what has to be saved first?

## Traps

- **Starting the sequence at 1 and 1.** Ask what position 0 holds. Let them run `zero-position`.
- **Returning the newer value.** Ask which box each name stands on when the loop ends. Let them run `position-six`, which gives the value one position too far.
- **Moving older before the sum is made.** Ask what the sum adds once older has changed. Let them run `example-1`, which gives 16.

## Prerequisites

- A function that calls itself, and where it stops.
- A loop that carries two values from one pass to the next.
