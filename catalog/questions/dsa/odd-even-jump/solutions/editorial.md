## Scan for every jump

Work out each walk on its own. A walk makes one jump at a time. For each jump, look at every later index and pick the destination: for an odd jump, the smallest value that is at least the current value; for an even jump, the largest value that is at most it. Ties go to the smallest index. A walk ends at the last index, or when no jump is possible.

Each start can visit up to 2n states, each state scans up to n indices, and there are n starts. That is O(n^3) time and O(n) space. It is correct, but far too slow for 20,000 values.

## Right to left, with a sorted list of values

Only two facts matter for each index: where its odd jump lands and where its even jump lands. Both land to the right, so once the later indices are settled, the earlier ones follow.

Walk the array from right to left and keep the distinct values seen so far in a sorted list. Each value remembers the smallest index that holds it. For an index with value `v`:

- The odd destination is the smallest value at least `v` in the list.
- The even destination is the largest value at most `v` in the list.

Then fill two tables from right to left. `can_odd[i]` says a walk that makes an odd jump from `i` can reach the end. It is true for the last index, and otherwise copies `can_even` at the odd destination. `can_even` works the same way with the even destination. Count the starts where `can_odd` is true.

On the first example, `arr = [4, 2, 4, 3, 1]`: index 1 (value 2) jumps odd to index 3 (value 3), then even to index 4, the last index, so it is good. Index 0 (value 4) jumps odd to index 2 (value 4), then even to index 3 (value 3). From index 3 there is no odd jump, so index 0 is not good.

Each search is O(log n), so with a balanced tree the whole pass is O(n log n) time and O(n) space. A plain array list pays a shift on every insert, which is cheap at this size.
