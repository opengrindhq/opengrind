## Pattern

Dynamic programming over positions: each position's best answer depends only on the smaller numbers before it. A tree over the values then speeds up the combining step.

## Key insight

For each position, record the length of the longest increasing run ending there and how many runs reach that length. Earlier positions with smaller values feed into it. When two earlier positions give the same best length, both of their counts must be added, not just one.

## Questions that lead there

1. How many subsequences does a list of 2,000 numbers have? Can you check each one?
2. For one position, which earlier positions can be followed by it?
3. If two earlier positions reach the same best length, what happens to their counts?
4. How can you find the best length and count among all the smaller values quickly?
5. Why do equal numbers never follow each other in a strictly increasing run?

## Traps

- **Keeping only one earlier position when lengths tie.** Ask: "Do both earlier positions lead to a valid run?" Let them run `tie-trap`.
- **Treating equal numbers as increasing.** Ask: "Is a run of 6s strictly increasing?" Let them run `equal-run`.

## Prerequisites

- Subsequences, and the difference between a subsequence and a substring.
- Dynamic programming over a list with a table of values per position.
