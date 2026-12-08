## Pattern

Two sequences read together, where each new pair can extend a chain that came before it, or start a new one.

## Key insight

Build the score for every pair of prefixes. A pair at the end of a choice either adds to the best score that came before it, or starts fresh. An earlier score below zero only drags the total down, so in that case start fresh.

## Questions that lead there

1. Take the lists [2, 2] and [3, 3]. How many pairs can a single choice score?
2. If you fix the last value taken from each list, what can the rest of the choice look like?
3. What is the best score for just the first value of each list? What about the first two values of one list?
4. When is it worth keeping an earlier score, and when should a new pair start fresh?
5. In what order can you fill the table, so every cell only reads cells that are already done?

## Traps

- **Scoring one pair only.** Ask: "Can you add another pair after the first one?" Let them run `two-pairs-trap`.
- **Letting an empty choice count.** Ask: "What if every product is negative?" Let them run `all-negative-trap`.

## Prerequisites

- Two-dimensional tables, filled row by row.
- Subsequences, and why the order of the chosen values matters.
