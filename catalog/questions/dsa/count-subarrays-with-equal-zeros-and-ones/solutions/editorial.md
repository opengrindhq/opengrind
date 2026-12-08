## Check every subarray

Any subarray is a start and an end position. For each one, count its ones, and it is balanced when the ones are exactly half its length. Checking all of them is correct, but a 5000-element array has about 12.5 million subarrays, and each check scans the subarray again. That is O(n^3) time and O(1) space, far too slow at the limit.

## Running total and counts

Give each 1 the value +1 and each 0 the value -1, and keep a running total. A subarray from just after position i to position j is balanced exactly when the running total at j equals the total at i: the steps inside cancel out. So every pair of positions with the same total is one balanced subarray.

Keep a count of how many times each total has appeared, starting with total 0 seen once for the empty start. At each element, update the total, add how many earlier positions had that total, then record it.

On the first example, `[0, 1, 1, 0, 1]`:

| Element | Total after | Earlier positions with that total | Count so far |
|---|---|---|---|
| start | 0 | - | 0 |
| 0 | -1 | 0 | 0 |
| 1 | 0 | 1 (the start) | 1 |
| 1 | 1 | 0 | 1 |
| 0 | 0 | 2 (the start and after the second element) | 3 |
| 1 | 1 | 1 (after the third element) | 4 |

The final count is 4. Each element is handled once, with one map lookup and one update: O(n) time. The map holds at most n + 1 distinct totals: O(n) space.
