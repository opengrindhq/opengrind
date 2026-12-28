## Set every cell

Each query is easy to apply. What's hard is that queries overwrite each other, so you can't add up what each one writes.

The simplest way is to do what the queries say. Start with a grid of zeros. For each query, write its value into every cell of its row or column. After the last query, add up the grid.

The picture below does this on the third example. Red marks the values each query overwrites. From the third query on, some of them are values we wrote and then lost.

<figure data-figure="set-cells"></figure>

It is correct, because it follows the rules exactly. But each of the `q` queries writes `n` cells, and the sum reads `n²` more. That is O(q · n + n²) time and O(n²) space. At the limits, it means 500 million writes on a grid of 100 million cells, which is too slow and too big.

Most of that work is thrown away. We want to write each cell once, with its final value.

## Work backwards and count the cells still free

A cell's final value comes from the last query on its row or its column. Everything before that query is overwritten.

So take the queries from last to first. The newest query can't be overwritten, so all its cells are final. After that, the first query to reach a cell is the one that decides it. We call a cell **free** until a query claims it.

Now look at one row query. Which of its cells are still free?

- If a newer query set the same row, none are. Skip the query.
- Otherwise, each column that is already fixed holds one cell of this row. The other `n - fixed columns` cells are free.

Every free cell in the row gets the same value. So the query adds `value × free` to the total, and the row becomes fixed. A column query works the same way, counting fixed rows.

The picture below walks the third example from the bottom of the list. Blue or orange cells are the ones a query claims. Green cells belong to newer queries. A crossed-out query claims nothing.

<figure data-figure="newest-first"></figure>

The code never builds the grid. It keeps only which rows and which columns are fixed, and how many there are of each.

### Why it is correct

Each cell is counted once, by the newest query that covers it. Older queries on that cell find its row or its column fixed, so they leave it out. A cell no query covers is never counted, and its value is 0, so the sum is still right.

### The near misses

- **Counting the full line** (a line is a row or a column). A new row doesn't always claim `n` cells. The picture below runs `cross-overwrite`, where a row and a column share a cell.

<figure data-figure="shared-cell"></figure>

- **Forgetting that a line is already fixed.** On `same-row-twice`, row 0 is set to 1, then to 2. The answer is 4. Without the check, the old query adds 1 × 2 as well and the total is 6.
- **Counting the wrong kind.** A row loses cells to fixed columns, not to fixed rows. On `column-fill`, three columns are set and no rows. Subtracting fixed columns gives 6, but the answer is 18.
- **A 32-bit total.** The sum can reach 10,000 × 10,000 × 100,000, which is 10 trillion. Use a 64-bit integer for it in C++ and Java.

### Cost

Each query takes constant work: one lookup, one subtraction and one multiplication. Marking the fixed rows and columns takes up to `n` entries each. That is O(n + q) time and O(n) space.
