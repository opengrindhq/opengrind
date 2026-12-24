You are given a list `citations`, one number for each paper a researcher has written. `citations[i]` is how many times paper `i` has been cited.

The researcher's **h-index** is the largest integer `h` for which at least `h` of the papers have `h` or more citations each. Return it. If no paper has been cited, the answer is `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= citations.length <= 5000`
- `0 <= citations[i] <= 1000`
- Counts can repeat, and they come in no particular order.
