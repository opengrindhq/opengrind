## Copy every value into one list

The simplest design copies every value, row by row, into one list when the iterator is made. Then `next` returns the value at a position and moves the position forward, and `has_next` checks whether the position is still inside the list. Empty rows vanish during the copy, so nothing special is needed later.

This is correct and each call is O(1). But the copy holds every value at once, so the extra space is O(N), where N is the number of values, up to 100,000 here.

## Keep a row pointer and a column pointer

Keep two indexes: the current row and the position inside that row. Nothing is copied.

The one subtle part is empty rows. Before answering, `has_next` moves forward past every row that has no values left. An empty row is simply one that is finished before it starts. Once the row index has moved past them, `has_next` answers whether a row is still inside the vector. `next` does the same skip, reads the value at the two indexes, and moves the column forward.

Take example-1, `vec` = [[7], [], [8, 9]]. The first `has_next` is true, since row 0 holds 7. `next` returns 7 and the column moves past it. The next `next` finds row 0 finished, skips the empty row 1, and returns 8 from row 2. `has_next` is true, `next` returns 9, and the last `has_next` skips row 2 and finds no row left, so it is false.

The pointers only move forward. Each row is passed once, so the total skipping over all calls is O(rows) and each call costs O(1) amortized. The extra space is O(1).
