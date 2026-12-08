## Scan from the smallest paper

Walk the list from the first paper. At position `i` there are `n - i` papers from there to the end, and each of them has at least `citations[i]` citations. So the h-index is at least `n - i` as soon as `citations[i] >= n - i`. The first position that passes gives the answer, because the papers before it fail the test and the h-index is the largest value that passes. This is O(n) time and O(1) space. It is correct, but the task asks for logarithmic time.

## Binary search for the first paper that is enough

The test "`citations[i] >= n - i`" is false for small `i` and true for large `i`. The citations rise as `i` grows, and the paper count `n - i` falls, so once the test passes it keeps passing. Search for the first position where it passes.

Keep a range `[lo, hi]` that holds the answer position. Check the middle. If it passes, the answer is at the middle or earlier, so move `hi` to it. If not, the answer is after the middle, so move `lo` past it. Each check halves the range.

On the third example, `citations = [1, 3, 3, 9, 10, 12]` and `n = 6`:

| lo | hi | mid | citations[mid] | n - mid | Passes? | Next range |
|---|---|---|---|---|---|---|
| 0 | 6 | 3 | 9 | 3 | yes | [0, 3] |
| 0 | 3 | 1 | 3 | 5 | no | [2, 3] |
| 2 | 3 | 2 | 3 | 4 | no | [3, 3] |

The range is now a single position, 3, so the h-index is 6 - 3 = 3.

The search makes about log2(n) checks, so O(log n) time and O(1) space.
