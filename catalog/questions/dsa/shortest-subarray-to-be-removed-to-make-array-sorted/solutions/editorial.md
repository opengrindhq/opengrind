## Try every block to remove

Pick the block to cut out: every pair of positions `left` and `right` gives a block `arr[left:right]`. Cut it out, look at what is left, and check that it reads in order. Keep the shortest block that passes.

This is correct because every possible answer is tried. It is slow: there are about n² blocks, and each check reads up to n values, so the total is O(n³) time and O(n) space. Fine for a short row, far too slow for 100,000 values.

## Join two runs

Two facts shape the solution. The kept part is a sorted run from the left end, joined to a sorted run from the right end. And once the left run is fixed, the right run has to start at the first place whose value is at least the last kept left value.

First find the sorted run that reaches the right end. Let `r` be where it starts; the block `arr[0:r]` is always a valid answer, so start with that length.

Then walk `left` forward while the left run stays sorted. Each time, move `r` forward until `arr[r]` is at least `arr[left]`. The block between `left` and `r` is then removed, with length `r - left - 1`. Keep the smallest one seen.

On the first example, `arr = [6, 2, 4, 1, 3]`:

| Left end kept | Right run starts at | Removed length | Best so far |
|---|---|---|---|
| nothing on the left | index 3 (value 1) | 3 | 3 |
| index 0 (value 6) | index 5 (past the end) | 4 | 3 |

At `left = 1`, the value 2 is smaller than 6, so the left run ends and the scan stops. The answer is 3.

Each pointer only moves forward, so the work is O(n) time and O(1) extra space.
