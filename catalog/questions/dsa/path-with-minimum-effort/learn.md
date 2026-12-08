## Pattern

Search over the answer. Guess a limit, then check whether a route stays within it.

## Key insight

For one limit, the question is yes or no: can you reach the corner using only steps no bigger than the limit? A bigger limit never makes the answer no when it was yes. So you can narrow the limit down by halving the range, and each check is a simple flood from the top-left.

## Questions that lead there

1. If a route works for a limit of 5, does it still work for a limit of 6?
2. What is the smallest and largest answer you could possibly get?
3. Can a good route ever go back up or to the left? What would stop it from doing so?
4. Is a step of exactly the limit allowed, or only one smaller than it?

## Traps

- **Moving only right or down.** Ask: "Can the cheapest route go back up?" Let them run `detour-up`.
- **Comparing strictly.** Ask: "Is a step exactly equal to the limit allowed?" Let them run `flat-bump`.

## Prerequisites

- Grids and neighbouring cells.
- A breadth-first walk that visits each cell once.
- Binary search over a range of whole numbers.
