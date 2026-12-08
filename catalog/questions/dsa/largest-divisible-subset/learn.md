## Pattern

Building the best answer for each prefix of a sorted list, where each answer extends an earlier one.

## Key insight

Divisibility passes along a chain: if a divides b and b divides c, then a divides c. Sorting first means a number can only be divided by smaller ones, so the best set ending at each number is built from the best sets ending at smaller numbers.

## Questions that lead there

1. When do two numbers belong together in the same set?
2. If the numbers are sorted, which numbers can divide a given one?
3. For a given number, what is the largest set that ends with it? What does that set depend on?
4. How do you find the answer once every number has its size?
5. How do you get the set itself, not just its size?

## Traps

- **Forgetting to sort.** Ask what happens when a small number that divides a large one shows up later in the list. Let them run `halving-chain`.
- **Ending at the biggest value.** Ask whether the best set has to contain the largest number. Let them run `largest-left-out`.
- **Taking each value that fits.** Ask whether taking a small value early can block a longer chain. Let them run `mixed-chains`.

## Prerequisites

- Divisibility, and that divisibility passes along a chain.
- Sorting a list and reading it from left to right.
- Remembering the best choice for each position, and where it came from.
