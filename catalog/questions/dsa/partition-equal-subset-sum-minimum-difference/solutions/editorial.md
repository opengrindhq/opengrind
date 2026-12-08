## Try every split

Each element goes into one of two groups, so with n elements there are 2^n splits. For each split, add up both groups and keep the smallest gap. That is always right, but it takes O(2^n * n) time, far too slow at 100 elements. It needs only O(n) space for the current split.

## Track reachable totals

For a split where one group sums to s, the gap is total minus 2 * s. So the goal is a reachable s as close to half the total as possible, from below.

Build a table: can[t] is true when some group of elements adds up to t. Start with can[0] true. For each element x, mark can[t] true whenever can[t - x] is already true. Walk t downward so each element is used at most once. Finally, scan s from 0 to half the total and keep the smallest total - 2 * s among the reachable s.

Walkthrough with [1, 6, 11, 5], total 23. After all four elements, the reachable sums are 0, 1, 5, 6, 7, 11, 12, 16, 17, 18, 22 and 23. Half the total is 11.5, so the largest reachable s at most 11 is 11, made by 6 and 5. The gap is 23 - 22 = 1.

Complexity: O(n * total) time and O(total) space. Here total is at most 10,000, so the table work is at most about a million steps.
