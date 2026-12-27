## Check every lamp for each query

A lamp far across the grid can light a query cell. So we can't tell from the cells nearby whether it is lit. And every query may switch lamps off, so the answer for one cell can change.

The simplest way is to keep the set of lamps that are on. For each query, go through them until one shares the cell's row, column or a diagonal. Then drop the lamps within one step of the query cell.

The picture below runs the fourth example. It asks about row 1, column 2 three times. Watch the lamps in its row go out.

<figure data-figure="each-lamp"></figure>

It is correct, because every lamp that could light the cell is tested. But a dark cell tests them all. With `L` lamps and `Q` queries that is O(L × Q) time, about 400 million tests at the largest sizes. The set takes O(L) space. We want an answer that doesn't depend on how many lamps there are.

## Count lit lamps on each line

A query doesn't ask which lamp lights the cell. It only asks whether some lamp stands on one of four lines: the cell's row, its column and its two diagonals. So keep one number for each line: how many lamps on it are on.

That needs a name for every diagonal. Going down one row and right one column adds one to both, so `row - column` stays the same. Going down one row and left one column keeps `row + column` the same. We call the first line the diagonal and the second the anti-diagonal.

<figure data-figure="line-names"></figure>

The grid can be a billion cells wide, so we can't keep a count for every line. Use four hash maps instead, one for each kind of line, holding only lines that had a lamp. A line with no entry counts 0.

A query then reads four counts, and the cell is lit if any is above 0. After answering, look at the nine cells around the query. For each lamp found on there, remove it from the set of lamps and take one off its four counts.

The picture below asks the same queries as before. Watch row 1: it counts 2, then 1, then 0.

<figure data-figure="four-counts"></figure>

### Why it's correct

Every lamp that is on is counted exactly once on each of its four lines. That is true at the start, and switching a lamp off keeps it true. So a count is above 0 exactly when a lamp on that line is on.

A yes or no for each line isn't enough. In the fourth example, one lamp of row 1 goes out while another still lights it. Marking the row dark would answer 0 to the second query, which is wrong. A count remembers that one lamp is left.

Lamps can be listed twice, and that breaks the count if you add both. The set of lamps catches it: add to the counts only when the position is new. The picture below leaves that check out.

<figure data-figure="repeated-lamp"></figure>

### Cost

Building the counts takes constant work for each lamp. A query reads four counts and looks at nine cells, and each lamp goes out at most once. That is O(L + Q) time on average, since a hash map lookup takes constant time on average. The maps and the set hold at most a few entries for each lamp, so the space is O(L), whatever the size of the grid.
