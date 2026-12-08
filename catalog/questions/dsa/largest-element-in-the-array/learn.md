## Pattern

One pass through the array, carrying the best value found so far.

## Key insight

After each element, the best value is the largest of everything seen so far. A single comparison with each new element keeps it up to date, so no sort is needed.

## Questions that lead there

1. What is the largest value you can name from the first element alone?
2. What happens to that answer when the next element is bigger?
3. What happens when it is smaller?
4. What should the answer be when every value is negative?
5. Can you finish with one pass over the array?

## Traps

- **Starting from zero.** Ask what the answer should be when every value is negative. Let them run `start-at-zero-trap`.
- **Skipping a position.** Ask which positions the loop actually visits. Let them run `second-slot-trap`.

## Prerequisites

- Arrays and indexing.
- Loops with a condition that updates a variable.
