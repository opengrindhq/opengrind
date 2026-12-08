## Compare every pair

An inversion is a pair of positions `i < j` with `nums[i] > nums[j]`. Check every pair and count the ones that qualify. That is correct and easy to write. It is O(n²) time, since there are about n²/2 pairs, and O(1) space. For 100,000 values that is billions of checks, too many.

## Merge sort with counting

Sort the array with merge sort, and count while merging. Suppose the two halves are already sorted. When the next right value is smaller than the next left value, it is smaller than every left value still waiting, and each of those left values sits before it. So one step adds all of them at once: the number of left values still waiting. Equal values take the left one first, so they are never counted.

On `[2, 4, 1, 3, 5]`, the first pass merges pairs: `[2, 4]`, `[1, 3]` and `[5]`. No inversions there. The second pass merges `[2, 4]` with `[1, 3]`. Take 1 first: both 2 and 4 are still waiting, so add 2. Take 3 next: only 4 is waiting, so add 1. The total is 3, the answer for the first example.

Each of the log n passes touches every value once, so the time is O(n log n). The space is O(n) for the second array.
