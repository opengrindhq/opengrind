## Rotate one step at a time

One rotation is easy. The last column goes to the front, and every other column moves one place right. The hard part is `k`, which can be a billion.

The simplest way is to do what the question says. In each row, move the last value to the front. Every row does the same, so the columns stay whole. Then repeat, `k` times in all.

The picture below runs this on the fourth example, with 5 columns and `k = 7`. Watch what the grid looks like after rotation 5.

<figure data-figure="one-rotation"></figure>

After 5 rotations the grid is back where it started. There are 5 columns, so each one has been in every place and come home. The first five rotations were wasted.

### Cost

Each rotation copies all `n × m` values, so the time is O(k × n × m). For a 200 by 200 grid and `k` at a billion, that is 40 trillion copies. This is far too slow. Each rotation builds a new grid, which takes O(n × m) space.

## Reduce k, then move each column once

A full round of `m` rotations changes nothing, however many rounds there are. So only the rotations left over after the full rounds count. That number is the remainder `s = k % m`, and it is always smaller than `m`.

The `s` rotations don't need doing one at a time either. Each one adds 1 to a column's place, so together they add `s`. Column `j` goes to place `j + s`.

If `j + s` is past the last column, the column goes round to the front. Taking the remainder by `m` once more gives the right place: `(j + s) % m`.

The picture below runs this on the same example, where `s = 2`. Watch which columns pass the end.

<figure data-figure="new-places"></figure>

The last `s` columns end up in front, and the others follow in their old order. This is rotating an array, done to every row by the same amount.

### Why it's correct

One rotation adds 1 to a column's place, and the last place goes back to 0. After `k` rotations the place has grown by `k`, less any full rounds. That is what the remainder gives. Every column moves by the same amount, so no two land in the same place and none is lost.

Skipping the first remainder is the usual mistake. Many people cut each row `k` values from the end and swap the two pieces. In Python, on `[[1, 2, 3], [4, 5, 6]]` with `k = 4`, there are only 3 values to cut. The row comes back unchanged, but the answer is `[[3, 1, 2], [6, 4, 5]]`.

The remainder must be by the number of columns, not rows. On the first example, dividing by the 2 rows leaves 0 rotations, but the grid does change.

### Cost

Each value is copied once, so the time is O(n × m), whatever `k` is. The new grid takes O(n × m) space.
