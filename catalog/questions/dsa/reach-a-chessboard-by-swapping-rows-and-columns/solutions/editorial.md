## Count mismatches against the alternating pattern

One swap moves a whole row or a whole column, so it changes many cells at once. A swap that helps one corner may spoil another.

Trying every order of swaps is hopeless. A board of size 30 has 870 possible first moves, and each leads to 870 more. We need to know what swaps can never change.

### Every row is one of two kinds

On a finished chessboard, any two rows are either the same or opposite in every cell. Swapping rows only changes their order. Swapping columns moves the same cells in both rows. So no swap can make two rows match, or stop them matching.

That means the starting board must already have this shape: every row is the top row or its opposite. The row's first cell says which one to expect. The picture below checks the third example, one row at a time.

<figure data-figure="two-kinds"></figure>

In code, `board[i][0] ^ board[0][0]` is 1 when row `i` must be the opposite. XOR gives 1 when two bits differ. So the check for a cell is `board[i][j] ^ board[i][0] ^ board[0][j] ^ board[0][0] == 0`.

One bad cell is enough to return `-1`, as the next picture shows.

<figure data-figure="broken-row"></figure>

### Two lines decide the whole board

Now the board is easy to repair. Swap columns until the values in the top row take turns, which is called alternating. Every other row is a copy or an opposite, so it alternates too. Row swaps do the same for the left column and every other column.

<figure data-figure="one-line-fixes-all"></figure>

The two jobs don't affect each other. A row swap may put an opposite row on top, but that only trades the roles of the two patterns below. The number of column swaps stays the same. So we solve each line alone and add the results.

### Count the wrong places

A line can alternate in two ways: 0 first or 1 first. Compare it with a pattern and count the places that differ, the mismatches.

A wrong 1 and a wrong 0 can trade places, so one swap fixes two mismatches. No swap can fix more. So the cost is half the count.

On an even size both patterns have the same number of 1s, so take the cheaper one. The picture below does this on the fourth example. Watch which pattern turns green for each line.

<figure data-figure="count-wrong"></figure>

If an even line doesn't hold as many 1s as 0s, it can't alternate, and the answer is `-1`. That is what stops the second example, where the top row is `1, 1`.

### An odd size has no choice

With five places, the pattern that starts with 0 has two 1s, and the other has three. Swaps never change how many 1s a line has. So the count of 1s picks the pattern, even when the other one looks closer.

<figure data-figure="odd-size"></figure>

Taking the cheaper pattern here would halve 1 mismatch and return 0, but the answer is 2. If the number of 1s fits neither pattern, return `-1`.

### Cost

The check reads each cell once, so this takes O(n²) time. Counting the two lines adds only O(n). The copy of the left column takes O(n) space.
