## Pattern

Choose a split point, pay for it, and carry the worst side forward. Solve the short ranges first, so each side is ready when it is needed.

## Key insight

After any guess, you have to plan for the worse of the two sides, since the number could be on either. So each range's cost is the cheapest guess, measured as the guess plus the larger side. Ranges are smaller than the whole, so a table filled from short to long works.

## Questions that lead there

1. Suppose you know the answer for every smaller range. What does the first guess in the whole range cost in the worst case?
2. After a wrong guess, which side must you plan for, and why?
3. What is the cost of a range with one number?
4. Which ranges must be solved before a given range, and in what order should you fill them?
5. How many ranges are there, and how many guesses does each one try?

## Traps

- **Guessing the middle.** Ask whether the middle is always the cheapest guess. Let them run `midpoint-trap`.
- **Planning for the cheaper side.** Ask which side the number can be on after a wrong guess. Let them run `cheap-side-trap`.
- **Recomputing sides.** Ask how many times the same range is solved in the plain recursion. Let them run `forty` and watch the plain recursion time out.

## Prerequisites

- Recursion, and the idea of a table that stores answers to smaller problems.
- Ranges of indexes, and filling a table in an order where dependencies come first.
