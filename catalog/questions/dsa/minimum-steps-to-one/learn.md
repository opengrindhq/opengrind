## Pattern

Fill a table of answers from the smallest value up, where each answer is built from smaller ones.

## Key insight

The last move onto a value comes from a smaller value: one less, or half or a third of it when that divides evenly. So the fewest moves to a value is one more than the fewest to the best of those smaller values, and each one is already known.

## Questions that lead there

1. How many moves do 2, 3 and 4 each take? List them.
2. Which earlier values could the best path to 10 have come from?
3. If you knew the answer for every value below 10, how would you get the answer for 10?
4. Why is it safe to look up a value that is smaller than the one you are working out?
5. In what order should the answers be filled, so every lookup is already known?

## Traps

- **Halving whenever possible.** Ask whether the halved value is always the cheapest next step. Let them run `halve-first-trap`.
- **Ignoring the divide by 3 move.** Ask which moves they used for 9. Let them run `no-thirds-trap`.
- **Dividing without checking.** Ask what a halving does to 5 when the division is not exact. Let them run `typical-five`.

## Prerequisites

- Recursion, and what it means for an answer to depend on smaller ones.
- Arrays indexed by value.
