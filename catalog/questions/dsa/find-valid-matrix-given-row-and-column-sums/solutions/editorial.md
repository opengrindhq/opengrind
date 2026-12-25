## Fill cells with what fits

Every cell belongs to two totals at once. A number that suits its row may spoil its column.

You could guess the cells and repair the totals that come out wrong. But one cell can hold anything from 0 to 100,000,000, and each repair disturbs another total. We want to place every number once and never change it.

### One line, cut twice

The two sets of totals add up to the same number. So lay the row totals end to end, and lay the column totals under them. The two lines are equally long. The picture below does this for the third example.

<figure data-figure="one-line"></figure>

Cut the line wherever either set has a cut. Each piece then lies inside one row and one column, and its length is the number for that cell. Every other cell holds 0. All the pieces of a row add up to that row's total, and the same goes for a column. So the answer is always there to be cut out.

### The fill

We don't need to draw the line. Go through the cells row by row, and keep what each row and each column still needs. A cell can take at most the smaller of its two needs. Give it exactly that, then take the amount off both.

The picture below runs this on the third example. Watch the needs at the ends of the rows and at the foot of the columns. Each time one reaches 0, that row or column is finished, and its later cells can only hold 0.

<figure data-figure="fill"></figure>

The result is `[[1, 0], [3, 3], [0, 2]]`. Making the best choice for the current cell and never going back is called a greedy algorithm.

### Why nothing is left over

Every amount comes off one row and one column. So the rows and the columns always need the same amount in total.

Suppose a row still needed something after its last cell. At each cell the row was the larger need, so every column was used up. The columns would then need nothing, while this row still needs something. That can't happen, because the two sides are equal. So every row ends full, and once the rows need nothing, neither do the columns.

### The trap: forgetting the column

It is easy to take the amount off the row and leave the column alone. The picture below does that with row totals 6 and 4 and column totals 5 and 5.

<figure data-figure="column-forgotten"></figure>

Both rows are right, so checking only the rows would not show the mistake.

### Cost

With R rows and C columns, the fill visits each of the R × C cells once and does constant work there. That is O(R × C) time. The matrix we return takes O(R × C) space, and the two lists of needs add only R + C.
