## Pattern

Only the two extremes of a list decide its spread, so shrink those and ignore the rest.

## Key insight

Each end can give up `k` from its side. The whole spread drops by `2k`, and the middle values can always be moved to fit. If that drop is more than the spread, the answer is zero.

## Questions that lead there

1. Which values decide the spread of a list?
2. If the largest value moves down by k, what happens to the spread?
3. Can the smallest value also move, and in which direction?
4. Do the values in the middle ever change the answer?
5. What is the smallest spread a list can have? Can it go negative?

## Traps

- **Only one end moves.** Ask: "Can the smallest value also move?" Let them run `one-side-trap`.
- **Negative answers.** Ask what a spread that is already smaller than 2k should come to. Let them run `no-floor-trap`.

## Prerequisites

- Finding the minimum and maximum of a list.
- Simple arithmetic on bounds.
