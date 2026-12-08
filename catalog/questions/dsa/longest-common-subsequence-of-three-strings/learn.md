## Pattern

Building an answer from the best answers for shorter prefixes, one cell for each combination of prefix lengths.

## Key insight

When the newest letters of all three strings match, that letter can end the shared subsequence, so the answer is one more than the answer for the three shorter prefixes. When they do not all match, at least one newest letter is useless, so the answer is the best of the cells one step back.

## Questions that lead there

1. Start with the two-string version. What does it compare at each step?
2. Why must the third string take part in the match, instead of being checked afterwards?
3. If the newest letters all match, what can you say about the rest of the answer?
4. If they do not all match, which letter can you drop?
5. How many cells are there for strings of length 100? What does each cell cost?

## Traps

- **Forgetting the third string.** Ask whether every shared letter must also appear in the third string. Let them run `forget-third-trap`.
- **Taking the smallest pairwise answer.** Ask whether the pairs can agree on one shared string. Let them run `min-pairwise-trap`.
- **Matching only two of the letters at a step.** Ask what happens when the first and third letters agree but the second does not. Let them run `single-no-match`.

## Prerequisites

- The two-string longest common subsequence and its table.
- Filling a table one row at a time.
