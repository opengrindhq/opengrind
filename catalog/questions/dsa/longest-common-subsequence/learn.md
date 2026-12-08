## Pattern

Comparing two sequences from their starts, where each pair of positions gives the answer for a shorter pair.

## Key insight

Look at the last letters of the two beginnings. If they match, the answer is one more than the answer for the two beginnings without them. If they do not match, one of the two last letters can be dropped, and the better of the two answers wins. Every answer rests on shorter answers, so a table over all pairs of beginnings fills in the whole problem.

## Questions that lead there

1. For single letters, when is the answer 1, and when is it 0?
2. Suppose the last letters match. Could a longer shared sequence avoid using them?
3. Suppose the last letters differ. Can both of them be in the answer? Which one can you drop?
4. Which earlier answers does each step read?
5. In what order must the answers be filled in?

## Traps

- **Matching greedily from the left.** Ask whether an early match can ever block a longer one. Let them run `greedy-trap`.
- **Counting shared letters.** Ask whether the order of the letters matters. Let them run `reversed-pair`.
- **Looking for a run of letters side by side.** Ask whether the letters of a subsequence must sit next to each other. Let them run `substring-trap`.

## Prerequisites

- Strings and their letters, and reading them by position.
- Two nested loops over positions, and a table built row by row.
