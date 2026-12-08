## Widen each letter's span, then pick the best set

Pick any letter `x` in the string. A good substring that holds `x` must hold all of its occurrences, so it has to reach from the first occurrence of `x` to the last. Every letter inside that range must also have all its occurrences inside, so the range keeps growing until nothing new is pulled in. The result is the smallest good substring that holds `x`. Call it the widened span of `x`.

Why this is enough: any good substring that holds `x` contains the whole widened span, and the widened span is good itself. So swapping in the widened span never adds an overlap and never adds length. Each letter gives one candidate, so there are at most 26 candidates.

The candidates are sorted by where they end. Keep a table: for each prefix of the sorted list, the best count and total length using only those candidates. A candidate is either skipped, or added after the last candidate that ends before it starts. Compare by count first, then by smaller total length.

Time `O(26 n)`: each widening pass scans the string, and there are at most 26 passes. Space `O(n)`.

Walkthrough on Example 1, the string `aabbcc`, which should return `aa`, `bb` and `cc`:

| Letter | First | Last | Widened span | Candidate |
|---|---|---|---|---|
| a | 0 | 1 | positions 0 to 1 | aa |
| b | 2 | 3 | positions 2 to 3 | bb |
| c | 4 | 5 | positions 4 to 5 | cc |

Sorted by where they end, the candidates are `aa`, `bb` and `cc`. The table starts at count 0. Adding `aa` gives count 1. `bb` starts at position 2, after `aa` ends at position 1, so it is added: count 2. `cc` is added the same way: count 3, total length 6. The answer is `aa`, `bb` and `cc`.
