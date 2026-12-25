## Reverse each row, then invert it

Both changes are easy alone. The care is in doing both to every cell, exactly once.

The plain way follows the statement. For each row, make a reversed copy. Then make a second copy of that with every value inverted. Since a value is `0` or `1`, `1 - value` inverts it: `1 - 0` is 1 and `1 - 1` is 0.

The picture below runs it on the fourth example, one row at a time. Watch the blue and orange cells: they show where the two end values go when the row is reversed.

<figure data-figure="two-copies"></figure>

It is correct, because it makes the two changes in the order asked. Each cell is written twice, so the time is O(n²), the number of cells. The new grid takes O(n²) space.

No solution can beat O(n²) time, because every cell of the grid must be read. But we can go through each row once instead of twice.

## Swap the two ends and invert

Look at the blue and orange cells again. The first cell goes to the last place, and the last cell goes to the first. They only trade with each other. The second cell trades with the second from the end, and so on.

Inverting doesn't care where a value stands. So we can invert each value while it moves, and one trade does both changes.

Put `left` on the first cell of a row and `right` on the last. Save both values. Write `1 - last` at `left` and `1 - first` at `right`. Then move both one step inward and repeat. Two positions that close in from both ends are called two pointers.

The picture below runs this on the same grid. Watch the green cells: each one is finished in a single step and never touched again.

<figure data-figure="trade-ends"></figure>

When the two ends are different, the row looks the same after the trade. That is right: moving changes both cells, and inverting changes them back. When the two ends are equal, both change.

### Why every cell is right

`left` is always as far from the start as `right` is from the end, so they are each other's place in the reversed row. Each trade puts both values in their reversed places, inverted once. Together the trades cover the whole row.

### The trap

In a row with an odd number of cells, `left` and `right` end up on the same cell, the middle one. Reversing leaves it in place, but it must still be inverted. So the loop runs while `left <= right`.

With `left < right` it stops too early, and the middle is never inverted. The picture below shows that version on the same grid.

<figure data-figure="middle-missed"></figure>

The test `one-cell-zero` catches it with the smallest grid. The only cell is a middle cell, so this loop returns 0 where the answer is 1.

On the middle cell the correct code needs no special case. `first` and `last` are the same value, so both writes put the same inverted value there.

### Cost

Each cell is handled once, so the time is O(n²). The code changes a copy of the grid, which is the answer it returns. Beyond that copy it stores two positions and two values, so the extra space is O(1).
