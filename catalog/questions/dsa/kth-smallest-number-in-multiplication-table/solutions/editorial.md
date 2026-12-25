## Try each value from the smallest up

Each row goes up from left to right, but the grid as a whole is in no simple order. The number 4 can sit in rows 1, 2 and 4 at once. Writing out every cell and sorting works for a small grid. The largest grid has 900 million cells.

So don't look for the cell. Guess the value, and count the cells that are at most the guess.

That count needs no list. Row `i` holds `i`, `2i`, `3i` and so on, so `x // i` of those jumps fit under a guess `x`. The row stops after `n` cells. So row `i` counts `min(n, x // i)` cells, with one division. The picture below counts for the guess 10.

<figure data-figure="one-count"></figure>

Now try 1, then 2, then 3. The first value whose count reaches `k` is the answer. The picture below runs this on the first example.

<figure data-figure="each-value"></figure>

It is correct, because every smaller value was tried and counted too few cells. But each value costs a pass over all `m` rows. That is O(m × answer) time and O(1) space, and the answer can be as large as 900 million.

## Binary search on the value

A bigger guess never counts fewer cells: every cell counted before still counts. So one count says something about many guesses at once. The picture below shows the counts. Watch where the columns first reach the top of the orange band.

<figure data-figure="count-grows"></figure>

We want the first guess whose count reaches `k`. Keep two values, `lo` and `hi`, with the answer always between them. Start them at 1 and `m × n`, the smallest and largest cells. Then count at the middle value, `mid`.

- If the count reaches `k`, the answer is `mid` or less. Move `hi` onto `mid`, which may be the answer.
- If the count is too small, the answer is above `mid`. Move `lo` to `mid + 1`.

Stop when `lo` and `hi` meet. The picture below runs this on the same example.

<figure data-figure="halve-values"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why the answer is in the grid

A guess need not be in any cell. In the example no cell holds 7. But the value we return is the first one whose count reaches `k`. A count only goes up at a value some cell holds, so some cell holds the answer.

### Where it goes wrong

Each row has `n` cells, so the cap is `n`. Capping at `m` returns 21 on `wide-table-trap`, but the answer is 6.

The count must reach `k`, not pass it. Asking for more than `k` cells returns 2 on `two-by-two-smallest`, but the answer is 1.

### Cost

One count does one division for each row, so it takes O(m) time. Each count halves the range. The widest range, 900 million values, takes about 30 counts. That is O(m log(m × n)) time. Only a few numbers are kept, so space is O(1).
