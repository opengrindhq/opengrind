## Pattern

Build answers for every small value first, then let each bigger value look up the answers it depends on.

## Key insight

The fewest squares for a total is one more than the fewest squares for the total left after taking one square away, taking the best such square. The smaller totals are always finished first, so each lookup is already known.

## Questions that lead there

1. What is the fewest squares for 1, 2 and 3? For 4? For 6?
2. Pick any total. Which square could be the last one you add? What does that leave?
3. Is the answer for what is left ever needed again? Could you store it?
4. Which totals must be filled in before you can fill in total n?
5. Does the first square you pick have to be the biggest one that fits?

## Traps

- **Taking the biggest square that fits.** Ask: "Could a smaller first square leave a better remainder?" Let them run `eighteen`.
- **Leaving n out of the squares.** Ask: "Can n itself be one of the squares?" Let them run `perfect-four`.

## Prerequisites

- Recursion, and why it can repeat work.
- Filling an array from left to right, with each entry built from earlier ones.
