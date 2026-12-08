## Pattern

Counting the ways to reach a position, where each position's count is built from a few earlier positions.

## Key insight

The ways to reach a step come from the ways to reach the steps just below it. Only the last two counts matter, so the whole staircase can be counted while keeping two numbers.

## Questions that lead there

1. Count the routes for one, two, three and four steps by hand. What do you notice?
2. What is the last move onto the top step, and how many kinds of last move are there?
3. How many routes reach the step below the top, and how many reach the one below that?
4. Does a step's count depend on anything further back than those two steps?
5. How much memory do you need to keep for each step after you have used its count?

## Traps

- **Two-step staircase.** Ask how many routes a staircase of two steps has, and to list them. Let them run `two-steps`.
- **Reducing the answer.** Ask whether the problem asks for a remainder. Let them run `top-of-range`.
- **Recomputing.** Ask how many times the same smaller step is counted in plain recursion. Let them run `top-of-range`, which is too slow for that approach.

## Prerequisites

- Recursion and its base cases.
- Adding up the counts from a few earlier steps in a loop.
