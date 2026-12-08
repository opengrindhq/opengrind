## Pattern

Two counters move through a grid of candidate pairs, one step at a time. Each call to the function rules out a whole row or column.

## Key insight

The result grows in both inputs. So when a pair is too big, every pair with the same second number and a bigger first number is too big too. That second number is finished, and you can move on.

## Questions that lead there

1. Write the brute force out loud. How many calls is that?
2. Pick one pair and ask the function about it. Which other pairs does that answer rule out?
3. If the value is too big, which direction is safe to move, and why?
4. If the value matches, can any other pair in the same row or column also match?
5. Where should the walk start so that it meets every answer on the way?

## Traps

- **Stopping at the first match.** Ask whether two pairs can give the same value. Let them run `sum-two-answers`.
- **Assuming the first number is the smaller one.** Ask whether the formula treats its inputs the same way. Let them run `cube-plus-y-swap`.
- **Forgetting to move after a match.** Let them run `one-pair-tiny` and watch the walk never end.

## Prerequisites

- Reading a function as a black box and reasoning about its monotonicity.
- Pairs of indexes moving through a range.
