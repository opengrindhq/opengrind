You are given a list `citations`, one number for each paper a researcher has written. `citations[i]` is how many times paper `i` has been cited. The list is sorted from the fewest citations to the most.

The researcher's **h-index** is the largest integer `h` for which at least `h` of the papers have `h` or more citations each. Return it. If no paper has been cited, the answer is `0`.

<figure data-figure="question"></figure>

Your algorithm must run in O(log n) time, where `n` is the number of papers.

## Constraints

- `1 <= citations.length <= 10^5`
- `0 <= citations[i] <= 1000`
- `citations` is sorted from smallest to largest. Counts can repeat.
