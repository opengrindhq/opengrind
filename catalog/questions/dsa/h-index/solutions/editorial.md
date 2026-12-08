## Try every h

The answer is some `h` between 0 and the number of papers. Try each candidate from the largest down. For a candidate `h`, count the papers with at least `h` citations. The first `h` with enough papers is the answer. Each count is a pass over the list, and there are up to `n` candidates: O(n²) time, O(1) space.

## Sort, then scan

Sort the counts from most to least. The paper at position `i` (counting from 1) has the `i`-th largest count. If that count is at least `i`, the top `i` papers all have at least `i` citations, so `i` is valid. Once a position fails, every later one fails too, so the valid positions form a run from the top. The last valid position is the answer: O(n log n) time, O(n) space for the sorted copy.

## Count into buckets

Sorting is more work than we need. The answer never goes above `n`, so any count above `n` can be treated as `n`. Put each paper into the bucket for its capped count. Then walk `h` down from `n`, adding each bucket to a running total. The total is how many papers have at least `h` citations. The first `h` where the total reaches `h` is the answer: O(n) time, O(n) space.

On the second example, `citations = [9, 4, 4, 1]`, with `n = 4`. Capping 9 at 4 leaves bucket 1 with one paper and bucket 4 with three papers:

| `h` | Bucket added | Running total | Total at least `h`? |
|---|---|---|---|
| 4 | 3 | 3 | no |
| 3 | 0 | 3 | yes, so the answer is 3 |

Three papers (9, 4 and 4) each have at least 3 citations, and no four papers do.
