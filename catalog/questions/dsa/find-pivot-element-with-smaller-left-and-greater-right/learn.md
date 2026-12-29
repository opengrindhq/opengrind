## Pattern

Prefix maximum and suffix minimum: carry the largest value from the left, and store the smallest value from the right.

## Key insight

A value beats its whole left side if it beats the largest value there. It is below its whole right side if it is below the smallest value there. Both numbers can be carried along the list, one comparison per index.

## Questions that lead there

1. Show `question`. Which value is the pivot here, and what did you check to be sure?
2. How would you test one index with no cleverness at all?
3. To test the left side, do you need every value on it? Which one is enough? And on the right side?
4. Show `scan-both-sides`, then step through it. What do two rows next to each other have in common?
5. How many looks could that take for 100,000 values?
6. Walking forward, how do you keep the largest value on the left without scanning again?
7. The right side hasn't been visited yet. Which direction would let you collect its smallest value? Show `smallest-from-here`, then step through it.
8. Which box do you read to learn about the values after index `i`, and why not box `i` itself?
9. Show `walk`, then step through it. For each value, which side rejects it?
10. What should the two numbers be when a side is empty?

## Traps

- **Comparing only the two neighbours.** Ask: "Could a value further away still break the rule?" Let them run `local-trap`.
- **Starting the largest value at 0.** Ask what happens when the pivot itself is 0. Let them run `single-zero`.
- **Allowing equal values.** Ask whether two equal values can both be a pivot. Let them run `all-equal-four`.
- **Reading the box at the same index.** It already includes the value being tested, so the value can never be below it. Let them run `example-1`.
- **Stopping before the last index.** Its right side is empty, which passes. Let them run `pivot-at-end`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running maximum or minimum.
