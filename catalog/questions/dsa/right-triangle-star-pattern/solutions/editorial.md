## Build each row from its count

The shape is easy to see. The slips are in the counting: how many stars a row needs, where the loop starts, and where it stops.

**The long way to write it.** Use two loops. The outer loop picks a row, and the inner loop adds one star at a time until that row is long enough. This is correct. For `n = 6` the inner loop adds 21 stars, one by one.

**The insight.** The row number is the star count. Row 1 needs one star, row 2 needs two, and row `i` needs `i`. So nothing has to be worked out or measured. Count `i` from 1 up to `n`, and make a row of `i` stars each time.

Most languages can make a string of `i` stars in one line, so the inner loop is no longer written out. The Java code still writes it, and does the same job. This saves code, not work: either way, every star is written.

The picture below makes the rows for `n = 6`. Watch the row number and the length of the orange row.

<figure data-figure="row-by-row"></figure>

**Why it is correct.** The loop visits every row number from 1 to `n` once, so no row is missing and none is made twice. Each row gets exactly as many stars as its number. New rows go to the end of the list, so they stay in order from top to bottom. For `n = 0` the loop never runs, and the list stays empty.

**The trap: one row too few or too many.** The loop has to include `n` itself. Stopping at `n - 1` drops the last row. On the test `one-row` that returns an empty list instead of one star. Starting at 0 is wrong too, because row 0 would be an empty string at the top of the list. The same test catches it.

Spaces are another slip. Row 2 is `**`, not `* *`. A single star has nothing beside it, so `one-row` still passes. The test `two-rows` catches it.

**The other trap: a stored string that is too short.** Some code stores one string of 20 stars and cuts every row from it. The picture below checks it on `n = 31`, the test `thirty-one-rows`.

<figure data-figure="stored-stars-run-out"></figure>

Every test up to `n = 20` passes, so the mistake is easy to miss. Making each row from its own number has no such limit.

**Cost.** The work is the number of stars we write. The picture below counts them for `n = 6`, with a second triangle to help.

<figure data-figure="half-of-a-rectangle"></figure>

The same picture works for any `n`. The grid has `n` rows of `n + 1` cells, and the answer is half of it: `n * (n + 1) / 2` stars. That grows like `n * n`, so the time is O(n^2). The list we return holds those stars, so the space is O(n^2) too. For `n = 50` it is 1,275 stars. The answer itself is that long, so no method can do less.
