## Pattern

Going round a loop with index arithmetic: a remainder turns any count into a real position.

## Key insight

A full lap ends where it began. So only what is left of `i + k` after the full laps decides the letter, and that is the remainder on the length.

## Questions that lead there

1. Show `question`. Which letter of the string becomes position 0 of the answer? And which becomes position 4?
2. How would you find one new letter with your finger on the string? Show `walk`, then step through it.
3. What happens at the step that leaves the last position?
4. How many steps is that for 100 letters and `k = 10,000`?
5. Now take `wolf` and `k = 9`. Where are you after 4 steps from the first letter? After 8?
6. So what did those 8 steps change? Show `jump` at its start, and ask what every number in one column has in common.
7. Position 0 plus 9 is 9. Which column is it in, and how would you work that out without drawing the grid? Step through `jump`.
8. What is the largest position this can ever give, and why is that safe?

## Traps

- **Reading letters already replaced.** Ask: "At position 3, is position 0 still the old letter?" Let them run `example-1`.
- **Taking away the length only once.** Ask what happens when `k` is more than two laps. Let them run `example-4`.
- **Counting backward.** Ask which letter comes one place after `a` in `abc`. Let them run `one-step-forward`.
- **Shifting along the alphabet.** Ask whether a letter that isn't in the string can appear in the answer. Let them run `example-3`.

## Prerequisites

- Reading a string by position, counted from 0.
- The remainder of a division.
