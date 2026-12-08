## Sort the numbers on every read

Keep every number that has arrived. `add_num` just appends it. On `get_intervals`, take the distinct numbers in sorted order and walk through them. A number that is exactly one more than the previous one extends the current range. Any other number starts a new range.

This is correct, but each read sorts everything again. With up to 30,000 numbers and 100 reads, the sorting is repeated 100 times. The time per read is O(n log n), and the space is O(n).

## Keep the ranges in order and update them on each add

Keep the ranges themselves, sorted by their first number. A new value can only change the ranges right beside it. The range before it might be extended, the range after it might be joined to it, or both, or neither needs a new single-value range. A value that is already covered changes nothing.

Take the first example: 5, 2, 9, then 3.
- Add 5: the ranges are `[5, 5]`.
- Add 2: no range starts at or before 2, and no range starts at 3, so `[2, 2]` is inserted before `[5, 5]`.
- Add 9: `[9, 9]` goes at the end. The ranges are `[2, 2]`, `[5, 5]`, `[9, 9]`.
- Add 3: the range `[2, 2]` ends at 2, right before 3, so it becomes `[2, 3]`. No range starts at 4, so `[5, 5]` stays apart.

Each add finds its spot by a binary search, which is O(log k) for k ranges, then changes at most one range, or inserts or removes one, which shifts the list in O(k) time. A read returns the list, O(k) time. The number of ranges is at most about half the number of values, so k is at most 5001 here. The space is O(k).
