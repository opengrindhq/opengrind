## Pattern

Counting with a recurrence: the answer for a board depends on the answers for smaller boards. When the board is very long, the recurrence is raised to a power instead of run step by step.

## Key insight

The last column is covered either by one vertical domino or by two stacked horizontal dominoes. Each choice leaves a smaller board, so the count for `n` columns is the sum of the counts for `n - 1` and `n - 2`. Stepping that rule `n` times is the same as raising a fixed 2 by 2 matrix to the power `n`, which can be done in about 50 squarings.

## Questions that lead there

1. How can the last column be covered, and what is left after each choice?
2. What are the counts for one, two and three columns? Do they follow a rule?
3. Which earlier counts does a new count depend on?
4. If the board were 10^15 columns long, how many steps would a loop need?
5. How many times does a number have to be doubled to reach a large power?
6. What must you do with each product before storing it, so the numbers stay small?

## Traps

- **Splitting into two-column blocks.** Ask whether every covering of three columns is made of two-column blocks. Let them run `three-columns`.
- **Forgetting the modulus.** Ask how big the count gets, and what the question asks for when the count is larger than the modulus. Let them run `modulo-reached`.

## Prerequisites

- Recurrences and dynamic programming over a row of states.
- Binary powers and repeated doubling.
