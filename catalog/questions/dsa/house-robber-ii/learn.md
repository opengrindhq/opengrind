## Pattern

A straight-row problem where the ring adds one pair of neighbours. Break the ring at that pair and solve the row.

## Key insight

The first and last houses are the only pair that can clash in the ring. So skipping one of them gives a straight row, and the answer is the better of two straight-row answers.

## Questions that lead there

1. If the houses were in a row, how would you choose between taking a house and skipping it?
2. Which pair of houses does the ring add as neighbours?
3. Can an answer take both of those houses? What must it skip instead?
4. If it skips one of them, what is left? Can you solve that as a row?
5. What is the answer when there is only one house?

## Traps

- **Ignoring the ring.** Ask whether the first and last houses can both be taken. Let them run `wrap-trap`.
- **Always skipping the first house.** Ask whether the best answer could take the first house. Let them run `ring-trap`.
- **One house.** Ask what is left after you skip one end of a single house. Let them run `single-house`.

## Prerequisites

- The straight-row house robber problem.
- Two running totals and what each one means.
