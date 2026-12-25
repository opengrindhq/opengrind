## Scan the row and column of each server

A server's company can be anywhere along its row or its column. Checking the four cells that touch it isn't enough.

The simplest way is to go and look. For each server, read along its row for another one. If the row has none, read down its column. If either line has another server, this one counts.

The picture below does this on the fourth example. Watch the last server, at row 2, column 3: it has to read both lines to the end.

<figure data-figure="look-around"></figure>

It is correct, because it checks the rule word for word. But the same cells are read again and again. Take a row whose left half is empty and whose right half is full of servers. Each of those servers reads the whole empty half before it meets another.

There can be `m·n` servers, and one search reads at most `m + n` cells. So the time is at most O(m·n·(m + n)). The space is O(1).

## Row and column totals

A server doesn't need to know where the others are, only whether there are any. One number for its row and one for its column say that.

Call the number of servers in a line its total. The server itself is always in it. So a total of 1 means nobody else is there, and a total of 2 or more means company.

Every server in a row shares that row's total, so we work it out once. One pass over the grid fills all the totals. Each server adds one to its row's total and one to its column's.

<figure data-figure="totals"></figure>

A second pass goes over the servers again. This time each one reads two numbers, however long its row and column are. Watch the two totals: one that is more than 1 is enough.

<figure data-figure="check"></figure>

### Why two passes

A total is only final when the whole grid has been read. In `[[1], [0], [1]]`, the top server looks alone until the last row is read. Deciding during the first pass gives 1, and the answer is 2.

### The near misses

- **Reading the row total only.** In that same grid no row holds two servers, so the row totals alone give 0. The two servers share a column.
- **Adding up the lines instead of the servers.** It is tempting to add every row total and column total that is 2 or more. In the first example that gives 2 + 2 = 4, but the answer is 3. The server at row 2, column 1 has company in both its lines and is counted twice.
- **Testing for at least 1.** Every server is in its own totals, so every server would pass. On a grid of one server that gives 1, and the answer is 0.

### Cost

Each pass visits every cell once and does constant work there, so the time is O(m·n). There is one total for each row and one for each column, so the extra space is O(m + n).
