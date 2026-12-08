Each total from 1 up to n needs some number of squares. The question is how the totals depend on each other.

## Try each square and recurse

For a total `n`, try every square `k * k` no bigger than `n`. Take that square away and find the fewest squares for what is left. Keep the smallest count, plus one for the square you took.

This is correct, but it solves the same smaller totals again and again. The number of calls grows exponentially with `n`, so it is fine for tiny totals and far too slow for large ones.

## Build answers from 1 up to n

Store the fewest squares for every total, starting from 1. For a total `t`, each square `s` no bigger than `t` gives a candidate: one square plus the answer for `t - s`, which is already stored because `t - s` is smaller. Take the smallest candidate.

The square `1` is always available, so every total has an answer.

Take 11 as the walkthrough. The squares up to 11 are 1, 4 and 9. The stored answers include 10 needing 2, 7 needing 4, and 2 needing 2. Then:

| Square | Left over | Answer for left over | Candidate |
|---|---|---|---|
| 1 | 10 | 2 | 3 |
| 4 | 7 | 4 | 5 |
| 9 | 2 | 2 | 3 |

The smallest candidate is 3, so 11 needs three squares: 9 plus 1 plus 1.

There are `n` totals, and for each one at most about `sqrt(n)` squares are tried. That is O(n sqrt(n)) time and O(n) space. With `n` at most 10,000 that is about a million steps.
