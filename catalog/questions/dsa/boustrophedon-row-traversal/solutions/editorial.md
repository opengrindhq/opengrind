## Walk every row forward and insert

Reading a grid row by row is easy. The hard part is the rows that must come out backwards.

Start with the walk you already know: every row, left to right. The first row can go straight on the end of the list. The second row can't, because its last value must come first.

So insert it. Remember the position where the row's values start in the list, and put each new value there. It lands in front of the values already added from that row, which turns the row around.

The picture below runs this on `[1, 2, 3]` and `[4, 5, 6]`. Watch the red cells on the second row. They are already in the list, and they have to move.

<figure data-figure="inserts"></figure>

The answer is right, but a backward row of `M` values moves 0, then 1, then 2 values, up to `M - 1`. That is about `M²/2` moves for one row. With `N` rows the time is O(N·M²). The list itself takes O(N·M) space.

## Read each row in its direction

The moves come from reading a row in one order and storing it in another. So read it in the order you need: **walk the backward rows backwards**, and every value can go on the end.

Count the rows from 0. Rows 0, 2, 4 and so on run left to right. Rows 1, 3, 5 and so on run right to left. So `i % 2` gives the direction of row `i`, and nothing needs to be remembered from the row before.

Inside a row, let `t` count the cells already read, and let `last` be the last column. A forward row reads column `t`. A backward row reads column `last - t`, which starts at the last column and ends at 0.

The picture below steps through the first example, one cell at a time. Watch where each new row starts, and that nothing in `out` ever moves.

<figure data-figure="wave"></figure>

Some languages can do the inner loop for you. In Python, `out.extend(row[::-1])` adds a whole row backwards. Write the loop at least once, because an interviewer may ask for it.

### Why it's correct

The rows are taken from top to bottom, as the question asks. In each row, `t` goes from 0 to `last`, so `last - t` also visits every column once. Every cell is read once, in the order it must appear.

The usual slip is at the end of a backward row. Written as a countdown, the loop has to include column 0. Stop one column early and the row's first value is lost. Every value after it then lands one place too early, as the picture below shows.

<figure data-figure="one-short"></figure>

A single row or a single column needs no special case. One row is only read forward. With one column, `last` is 0, so both directions read the same cell.

### Cost

Each of the `N·M` cells is read once and added once, so the time is O(N·M). The list returned holds every value, so the space is O(N·M). Beyond that list, the walk keeps only a few numbers.
