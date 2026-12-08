## Pattern

Adding up a value over every range in which it is the smallest, by finding how far each value reaches on each side.

## Key insight

Each piece has one smallest value, so each value can be credited with the pieces it owns. A value owns the pieces that extend left until a smaller value stops them, and right until a smaller value stops them. Two passes with a stack find those stopping points for every value at once. Ties need one rule on one side, so no piece is owned twice.

## Questions that lead there

1. Each piece of the array has how many smallest values? What does that tell you about counting?
2. For one value, how far can a piece that it owns reach to the left? To the right?
3. What decides where those reaches stop?
4. How do you find the nearest smaller value for every position in one pass?
5. If two equal values sit in one piece, which one should own it, and how do you make that happen?

## Traps

- **Counting only one side.** Ask: "A value can be the smallest of pieces that run far to its right. Where are those pieces counted?" Let them run `rising-run`.
- **Counting ties twice.** Ask what happens to a piece whose two smallest values are equal. Let them run `equal-pair`.

## Prerequisites

- Monotonic stacks, and what the entry under the top means.
- Modular arithmetic, and taking the modulo before a product grows too large.
- Why an O(n²) scan is too slow at 30,000 values.
