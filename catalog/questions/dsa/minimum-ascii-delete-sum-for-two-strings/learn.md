## Pattern

Compare two sequences one prefix at a time, and build the answer for each pair of prefixes from the answers for smaller pairs.

## Key insight

Deleting from both strings to make them equal is the same as keeping a common subsequence. The deleted letters cost their values, so the problem turns into finding the most valuable common subsequence.

## Questions that lead there

1. If you delete letters to make two strings equal, what is left in each string?
2. What do the kept letters have in common across the two strings?
3. When the last letters of two prefixes match, is it always right to keep them?
4. When they do not match, which of the two shorter prefixes should you consider?
5. How many prefix pairs are there, and how many of them does one answer depend on?
6. Do you need the whole table, or only the last row you computed?

## Traps

- **Taking the smaller letter first.** Ask: "Would keeping the smaller letter ever save more?" Let them run `trap-greedy-smaller`.
- **Comparing letter counts only.** Ask: "Do the two strings have to match position by position?" Let them run `trap-order-matters`.
- **Keeping the longest shared sequence instead of the most valuable one.** Ask: "Is a longer kept sequence always worth more?" Let them run `trap-length-not-value`.

## Prerequisites

- Working with prefixes of two strings.
- Filling a table where each cell depends on cells already filled.
- Character codes and summing them.
