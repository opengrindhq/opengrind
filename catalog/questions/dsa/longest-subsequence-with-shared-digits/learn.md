## Pattern

Dynamic programming over a sequence, where the stored state is a group of values (here, digits) rather than a position.

## Key insight

Two numbers can sit next to each other when they share a digit. So what matters about the chains built so far is only the best length for each digit. A new number can extend the longest chain that ended in any of its own digits. Ten slots replace a look back at every earlier number.

## Questions that lead there

1. Write the brute force for a chain: for each number, which earlier numbers can come right before it? What does that cost for 100,000 numbers?
2. Which parts of a subsequence must stay in their original order, and which can be skipped?
3. Suppose you know, for each digit, the longest valid chain that ends in a number containing it. Which of those values does a new number need?
4. If a new number has the digits 3 and 8, why is the best chain before it found under those two digits alone?
5. After you extend a chain, which digits should you update?
6. How many digits can one number have, and what does that make the work per number?

## Traps

- **Only matching the last digit.** Ask whether 12 and 21 can sit together in a chain. Let them run `last-digit-trap`.
- **Keeping every number that fits.** Ask whether taking a number can block a better one after it. Let them run `greedy-trap`.

## Prerequisites

- Subsequences, and why the original order must be kept.
- Simple dynamic programming: a stored best value that extends earlier results.
