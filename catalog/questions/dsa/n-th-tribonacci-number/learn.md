## Pattern

Build each term from the terms just before it, in order, and hold only what the next one needs. This is dynamic programming along a line.

## Key insight

Each term needs only the three before it. Start from the three given terms and move up, holding just three values, and every term is worked out once.

## Questions that lead there

1. Show `question`. What goes in box 3? Which boxes did you read to fill it?
2. If a function had to find term 5, what would it need first? Where could it stop asking?
3. Show `calls`, then step through it. Which three values does each sum add? Which sum is made twice?
4. What would that do to the work at term 37? What was thrown away that we could have used?
5. Which three terms do you know before doing any work? What can you work out from them?
6. Show `keep-three`, then step through it. Which boxes does each new box read? Why can the one left behind be crossed out?
7. After `n` steps, which of the three values stands on term `n`? Where do the other two stand?
8. When all three names move up one box, what has to be worked out first?

## Traps

- **Adding two terms instead of three.** Ask which terms term 4 adds together. Let them run `four-index`, which gives 3 and not 4.
- **Returning n itself for the given terms.** Ask what term 2 holds. Let them run `two-index`.
- **Returning the last of the three values.** Ask which box each name stands on when the loop ends. Let them run `three-index`, which gives a term too far along.
- **Moving the first value before the sum is made.** Ask what the sum adds once that value has changed. Let them run `four-index`, which gives 5.
- **Recursion with nothing kept.** Ask how many times term 3 is worked out on the way to a large term. Let them run `max-index`, which runs out of time.

## Prerequisites

- A function that calls itself, and where it stops.
- A loop that carries a few values from one pass to the next.
