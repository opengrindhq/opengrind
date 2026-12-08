## Walk the tree one row at a time

Keep the current row as a list, starting with the root. For each node in the row, add its left child and then its right child to the next row, skipping missing children. When the next row is empty, the current row is the deepest one. Its first node is the answer, because every row is kept in left-to-right order.

Walk through example 2, `[7, 3, 8, null, 4, 6, 10]`:

- Row 0 is `7`. Its children make row 1: `3, 8`.
- Row 1 is `3, 8`. Node 3 has only a right child, `4`. Node 8 has children `6` and `10`. Row 2 is `4, 6, 10`.
- Row 2 has no children, so the walk stops. The first node of that row is `4`.

Time is O(n): each node is handled once. The extra space is the width of the widest row, which is O(n) in the worst case.

A depth-first walk that goes left first and keeps the first node it reaches at each new depth also works, with extra space equal to the tree's height. The row walk is shown here because it needs no recursion, and a tree of 10,000 nodes can be 10,000 levels deep.
