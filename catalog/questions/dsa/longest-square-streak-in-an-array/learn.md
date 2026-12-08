## Pattern

Chains of lookups: each value points to a next value, and you follow the pointers from every start.

## Key insight

A subsequence can skip any value, so only the set of values matters. And a chain of squares grows so fast that from any start it has only a few steps.

## Questions that lead there

1. Does the order of the list matter for a streak? Why not?
2. What does it cost to check whether a value is in the list? How can that be cheaper?
3. Starting from one value, how many times can you square before the number is too large to be in the list?
4. So what is the total work if you start from every value?
5. What should you return when no streak has two values?

## Traps

- **Requiring neighbours.** Ask: "Must the streak's values sit next to each other in the list?" Let them run `adjacent-trap`.
- **Starting from the smallest value.** Ask: "Is the best streak always the one that starts smallest?" Let them run `smallest-start-trap`.
- **Counting squarings.** Ask: "How many values are in the streak made of 2 and 4?" Let them run `steps-trap`.

## Prerequisites

- Hash sets and constant-time membership.
- Squaring and the size limits of integers.
