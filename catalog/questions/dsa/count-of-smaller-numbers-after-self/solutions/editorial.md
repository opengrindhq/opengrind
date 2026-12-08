## Compare with every value after it

For each position, count the values after it that are strictly smaller. This is simple and correct. It compares every pair of positions, so for 100,000 values that is about 5 billion comparisons: O(n²) time and O(1) extra space.

## Keep the values seen so far in sorted order

Walk from right to left and keep the values already seen in a sorted list. For a new value, a binary search finds the position where it would go. That position is the number of smaller values seen so far, which is exactly the answer. Then insert the value at that position so the list stays sorted.

The search takes O(log n) time, but inserting shifts the elements after it, so the total is O(n²) in the worst case. The extra space is O(n).

## Count with a Fenwick tree over the values

The values only range from −10,000 to 10,000, so index the counts by value. A Fenwick tree (binary indexed tree) stores counts over those positions and answers two questions in logarithmic steps: how many values are stored below a position, and how to add one at a position.

Walk the list from right to left. For each value, ask how many stored values are below it, which is a prefix count over positions below its own. That is the answer for this position. Then add one at the value's own position.

On the first example, `[3, 0, 4, 1, 3]`, the walk from the right goes like this:

| Position | Value | Stored values below it | Count |
|---|---|---|---|
| 4 | 3 | none | 0 |
| 3 | 1 | none | 0 |
| 2 | 4 | 1 and 3 | 2 |
| 1 | 0 | none | 0 |
| 0 | 3 | 0 and 1 | 2 |

Each value adds one entry, and each query and update takes O(log V) steps, where V is the number of possible values, 20,001 here. The total is O(n log V) time and O(V) extra space.
