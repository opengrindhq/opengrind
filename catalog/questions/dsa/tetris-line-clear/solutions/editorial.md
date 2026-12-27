## Drop every orientation

The best drop may need any turn and any column, and the board doesn't say which. But there are few to choose from. A piece has four turns, and each fits in at most 12 left columns. That is under 48 drops, so we can afford to try them all.

Two parts of each drop need care: turning the piece, and finding where it lands.

### Turn the piece with a swap

Write each cell of the piece as `(r, c)`: how far up it is, and how far right, from the piece's bottom left corner. A quarter turn to the left sends `(r, c)` to `(c, -r)`. Then slide the piece back, so its smallest row and column are 0 again.

The picture below turns the J four times. Follow the orange cell.

<figure data-figure="turning"></figure>

One rule makes every turn of every piece, so only the seven shapes need typing in. Some pieces look the same after a turn, such as the O. Trying them again costs a little time and can't change the largest count.

### Find the landing row with a subtraction

We could lower the piece one row at a time and check for a hit. There is a shorter way. Let `top[c]` be the height of column `c`, up to its highest filled cell. A cell that is `r` up in the piece, over column `c`, can't let the piece's bottom go lower than row `top[c] - r`.

All four cells move together. So **the piece lands at the largest of these four numbers.** The cell that gives it is the one that touches first.

The picture below drops each turn at the right edge of the fourth example. In the second step, watch which cells touch: they aren't the lowest ones.

<figure data-figure="landing"></figure>

### Count the full rows

Before any drop, count the filled cells of each row. For each turn, count how many cells the piece adds to each of its rows. After landing, a row is full when the two counts make 12. Only the rows the piece reaches can change, so four checks are enough.

The picture below fills in the count for every drop. The board shows the last drop of each line, the one at the right edge.

<figure data-figure="every-drop"></figure>

After two quarter turns, the drop at left column 9 clears two rows. The piece as it was given clears only one.

### Why it's correct

Every allowed drop is one turn and one left column, and we try each of them. The landing row is exact. One row lower, the touching cell would be inside the stack or below the floor. At any higher row, all four cells are above everything in their columns, so nothing stops the piece early.

The near-miss is to look only at the piece's lowest cells. On `example-4` that sinks the bar of the J into the stack, and the answer comes out as 1, not 2. Another is to use the first empty cell of a column as its height. On `buried-hole` that puts the piece inside a covered gap and returns 2, not 1.

### Cost

Reading the board takes O(h) time for `h` rows, since the width is fixed at 12. Each of the drops, under 48, takes the same small amount of work however tall the board is. So the total is O(h) time.

The count for each row takes O(h) space. The column heights and the piece have a fixed size.
