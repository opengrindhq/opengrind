## Pattern

A choice at each step, where the best answer for the whole is built from the best answers for smaller pieces, which repeat.

## Key insight

The cost of turning two words into each other depends only on pairs of prefixes. Each pair is solved once, and its answer is reused by every pair that needs it.

## Questions that lead there

1. Look at the last letter of each word. What are the moves that fix the end?
2. After one move, what smaller problem is left? Is it the same kind of problem?
3. How many different pairs of prefixes can ever come up?
4. What does an empty word cost to turn into a word of length k?
5. Which earlier answers does each new answer need? Can you drop the ones you no longer need?

## Traps

- **Counting a swap as two changes.** Ask how many single changes a swap takes. Let them run `trap-replace`.
- **Forgetting the empty-word row.** Ask what the answer is when one word has no letters. Let them run `trap-empty-first`.
- **Solving the same pair twice.** Ask how many distinct pairs of prefixes there are. The plain recursion is too slow on `large-random`.

## Prerequisites

- Recursion and the idea of a subproblem.
- Two-dimensional tables built row by row.
- Strings indexed by position.
