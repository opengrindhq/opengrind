## Only same-count neighbours move

Two numbers with different set-bit counts never trade places, so the sequence of counts along the array never changes. Inside a stretch of neighbours that all share a count, any order can be reached.

## Keep swapping while allowed

Scan the array and swap any neighbours that are out of order and share a set-bit count. Repeat the scan until a full pass makes no swap, then check the order. When it stops, every stretch of equal counts is in order, so the result is the same as the next approach. Each scan costs O(n) and there can be up to n scans, so the time is O(n^2). The copy costs O(n) space.

## Sort each run

Split the array into runs: stretches of neighbours with the same set-bit count. Sort each run on its own and put the runs back in their original order. Then check that the whole array is ascending. Sorting costs O(n log n) time in total and O(n) space.

Walk through `[6, 5, 8, 9]`. The set-bit counts are 2, 2, 1, 2, so the runs are `[6, 5]`, `[8]` and `[9]`. Sorting the first run gives `[5, 6]`. Joining the runs gives 5, 6, 8, 9, which is in order, so the answer is true.
