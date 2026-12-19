## Mark rows and columns in sets

One zero clears a whole row and a whole column. The hard part is that a zero you write looks exactly like a zero the grid was given.

The first idea is to clear as you scan: read the cells row by row, and at each zero clear its row and its column.

The picture below runs that on the first example: the grid as given, the same grid as the scan changes it, and the right answer. Watch the step after the first zero. The scan clears row 1 and column 1, then moves one cell right and reads a zero it just wrote. It can't tell that zero from a given one, so it clears column 2 as well. By the end, only one cell keeps its value.

<figure data-figure="clear-on-sight"></figure>

The fix is to read every zero before changing anything. A first pass only reads. For each zero, it puts the row number in a set called `rows` and the column number in a set called `cols`. A set is a collection that keeps each number once.

A second pass then clears. A cell becomes zero when its row is in `rows` or its column is in `cols`. This pass asks only the sets, never the grid, so a zero it writes can't clear anything more.

The picture below starts after the first pass, with both sets filled, and clears one row at a time.

<figure data-figure="two-sets"></figure>

The sets are filled while the grid is still as given. So they name exactly the rows and columns of the given zeros, and the second pass clears exactly those.

Both passes visit each of the `m × n` cells once, and a set lookup takes constant time on average. That is O(m × n) time. The sets hold at most `m + n` numbers, so the extra space is O(m + n).

## Use the first row and column as markers

The sets can live inside the grid. Each row has a cell that can say "clear me": its left cell, in column 0. Each column has its top cell, in row 0. A zero written there is a marker. So when an inner cell holds a zero, write a zero into its row's left cell and its column's top cell.

But markers overwrite the values of the top row and the left column. Afterwards, a zero in the top row could be a marker or a given zero, and they look alike. Only a given zero means "clear the whole top row too".

So before writing any marker, save two flags. `top_zero` says whether the top row held a zero. `left_zero` says whether the left column did.

The picture below runs this on a grid with a zero in the middle and one at the top right. The grey cells of the top row and left column are where markers go. Watch the second step: the middle zero puts its column marker into the top row, right beside the given zero. From then on, nothing in the grid tells the two apart. `top_zero` does.

<figure data-figure="markers"></figure>

The inner cells are cleared by the markers alone. A zero at a column's top clears that column, marker or not. That is right either way: a given zero there must clear its column too.

The top row and the left column are cleared last. With `top_zero` true, clearing the top row first would turn every column's top cell into a zero, and every inner cell would then be cleared.

A version that skips the flags passes the first example, whose top row and left column hold no zero. On the grid above it leaves the top-left 1 in place: the `top-and-inner-zero` test catches it.

The flags take one pass over the top row and the left column. Each cell is then read once to write markers and once to clear. That is O(m × n) time. The extra space is two flags, so it is O(1).
