## Pattern

Fill the positions in order, and keep only what the rest of the choice depends on. Here that is the set of numbers already used, not the order they were placed in.

## Key insight

Each position's test depends only on the position and the number placed there. So what matters for the next step is which numbers are still free. Keep one count for each set of used numbers, and the number of sets is small enough to visit them all.

## Questions that lead there

1. How many orderings are there for n = 15?
2. When you fill position 4, what decides which numbers are allowed?
3. Do two different orders that used the same numbers behave differently from here on?
4. How would you write down a set of numbers compactly?
5. For each set, how many sets can you reach by adding one more number?

## Traps

- **Forgetting the last position.** Ask whether the last position still has to pass the test. Let them run `four`.
- **Checking one direction only.** Ask whether a position may hold a number that divides it. Let them run `two`.

## Prerequisites

- Recursion and backtracking over choices.
- Bit operations: setting, testing and counting bits.
- Dynamic programming over a small set of states.
