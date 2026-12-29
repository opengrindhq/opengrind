## Place the rows from the top

Swapping two neighbouring rows is easy. The hard part is knowing which row should end up where, because every swap also moves a second row.

The simplest way is to try every order of the rows. For each order that works, count the pairs of rows that changed order. That is its cost, because one swap changes the order of one pair only. But 10 rows already have more than 3 million orders, and we may get 200 rows.

So look at the places first. The picture below marks every cell above the main diagonal with a dot. Watch what each place asks of its row.

<figure data-figure="needs"></figure>

Only the zeros at the right end of a row matter. Place `i` needs `n - 1 - i` of them, one fewer than the place above. So we can replace each row by a single number.

The picture below counts them on the last example.

<figure data-figure="count"></figure>

Now fill the places from the top. The top place asks for the most, so it has the fewest rows to choose from. For each place, look down from it and take the **first** row with enough zeros. Bring it up one swap at a time.

Watch the rows it passes. They slide down one place and keep their order.

<figure data-figure="place"></figure>

### Why the first row that fits is right

Say the best order puts another row here, one that fits but started further down. Exchange the two rows in that order. The picture below does it for the top place.

<figure data-figure="nearest"></figure>

Both rows still fit, so the new order works. It needs fewer swaps, because the first row was already above the other.

So there is always a best order with the first fitting row here. Bringing it up costs one swap for each row it passes, and no swap is wasted. Then the same choice comes back for the places below. Taking the best choice at each place and never going back is called **greedy**.

Taking the row with the *most* zeros also gives a working order, but not the cheapest. On the last example it pulls the all-zero row to the top first and pays 6 swaps, not 5.

### When there is no answer

If no row from place `i` down has enough zeros, the answer is -1. The picture below shows it on the second example.

<figure data-figure="stuck"></figure>

This is final, even if we have filled some places already. Every row that is left fits only places below `i`. There is one more of those rows than there are places below `i`, so one of them has nowhere to go.

### A shortcut that breaks

It is tempting to exchange the chosen row with the row in its place, and add the distance. The picture below does that on three rows that end with 0, 1 and 2 zeros.

<figure data-figure="trade"></figure>

Real swaps only join neighbours. They push each passed row down by one, so the list of counts must shift too.

### Cost

Counting the zeros reads each cell at most once. Then each of the `n` places looks at up to `n` rows and shifts up to `n` counts. That is O(n²) time. We keep one count for each row, so it takes O(n) space.
