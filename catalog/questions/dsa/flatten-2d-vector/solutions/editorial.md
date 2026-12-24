## Copy every value into one list

Reading along one row is easy. The hard part is getting from one row to the next, because some rows are empty.

The simplest way is to get rid of the rows. The constructor copies every value, row by row, into one list called `values`. Then `next` reads along that list, and `has_next` checks whether the reading position is still inside it.

The picture below does this for the fourth example, `vec = [[5], [], [], [8, 3], [], [6]]`. Watch what the empty rows add.

<figure data-figure="copy-all"></figure>

It is correct, and every call after the first is O(1). But the constructor stores all `N` values a second time, which is O(N) space. It also does all of that work even if the caller wants only one value.

## Keep a row pointer and a column pointer

The rows already hold the values in order. So we only need to remember where we are: a row, and a place in that row. These two indexes are called a row pointer and a column pointer.

`next` returns the value at the place and moves one place right. After the last value of a row, the place equals the number of values in the row. That row is used up.

**An empty row passes the same test.** It holds 0 values, and we enter every row at place 0. So it is used up before it gives anything, and it needs no special case.

Both methods therefore start with the same small loop. While the current row is used up, go to place 0 of the next row. The loop stops at a value, or when no rows are left.

The picture below runs this on the same example. Watch the first `has_next`, which passes three rows in one call.

<figure data-figure="two-indexes"></figure>

### Why it is correct

A row is passed only when its place has reached its end. By then every value in it has been returned, so passing it loses nothing. When the loop stops with a row still there, the place is on a value. So checking for a row is all `has_next` needs.

`has_next` may move past used-up rows, but it never moves past a value. That is why calling it twice gives the same answer. The `trap-repeated-has-next` test checks this.

### One row is not enough

It is tempting to write the check as an `if`. The picture below runs that version on `[[3], [], []]`. It passes one row, stops at an empty one, and says a value is left.

<figure data-figure="one-row-trap"></figure>

The opposite mistake is to look only at the current row. On `[[], [5, 6]]`, the `edge-empty-first-row` test, that version says nothing is left at the very first call.

`next` needs the loop too. The caller may ask for a value without calling `has_next` first, as the last `next` in the fourth example does.

### Cost

One call can pass many rows. But the row pointer never goes back, so each row is passed at most once over the iterator's whole life. With `R` rows and any number of calls, that is O(R) steps in all, plus constant work for each call. Spread over the calls, this is called O(1) amortized time.

Only two indexes are stored, so the extra space is O(1). The C++ code is the exception. It copies `vec` into the object so that it stays valid, which is O(N). Keeping a pointer to the caller's vector avoids that, as long as the vector outlives the iterator.
