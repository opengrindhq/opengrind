## Sort every cell

Each row is in order, but the rows are not in order with each other. So no single row tells you which value is in the middle of all the cells.

The simplest way is to forget the rows. Put every cell into one list, sort it, and read the middle position. The number of cells is odd, so there is exactly one middle.

The picture below does this on the first example.

<figure data-figure="sort-cells"></figure>

With `N × M` cells this takes O(N × M × log(N × M)) time, and O(N × M) space for the list. It puts every cell in order to read just one. It also ignores that each row was already sorted.

## Binary search on the value

Instead of finding where the median is, guess what it is. Say the guess is 5. Count the cells that are 5 or less. That count tells you which side of the guess the median is on.

The count is quick, because each row is sorted. The picture below makes one guess. Watch where the blue cells end in each row.

<figure data-figure="one-guess"></figure>

The median of 9 cells is the fifth in sorted order. In general it is in place `need = (N × M + 1) / 2`, counting from 1. A guess has enough cells when its count reaches `need`.

A bigger guess never counts fewer cells. The picture below shows the count at every guess. Watch where the columns first reach the top of the orange band, the count needed.

<figure data-figure="count-grows"></figure>

We want the first guess with enough cells, and we don't need to work out all those columns. Keep two values, `low` and `high`, with the median always between them. Start them at the smallest and the largest cell. The smallest is the first cell of some row, and the largest is the last cell of some row. Then count at the middle value, `mid`.

- If the count reaches `need`, the median is `mid` or less. Move `high` onto `mid`, which may be the median.
- If the count is too small, the median is above `mid`. Move `low` to `mid + 1`.

Stop when `low` and `high` meet. The picture below runs this on the same example.

<figure data-figure="halve-values"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A value is crossed out for one of two reasons. It counts too few cells, or a smaller value also counts enough. The median is the smallest value that counts enough, so it is never crossed out.

A guess need not be in the matrix, but the answer always is. The count reaches `need` for the first time at the answer, and a count only goes up at a value some cell holds.

### A trap

Count the cells at most the guess, not the cells below it. In `single-row-distinct` the row is 1, 2, 3, so `need` is 2. Two cells are at most 2, but only one is below 2. Counting below rejects the right guess and returns 3.

### Cost

Each count does one binary search in each of the `N` rows, which is O(N × log M). Each count also halves the range of values, and a range of a billion takes about 30 counts. That is O(N × log M × log(max value)) time. Only a few numbers are kept, so space is O(1).
