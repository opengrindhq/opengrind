## Work out every formula from scratch on each read

A plain number is easy to keep. A formula is harder, because its value can change when nobody touches its cell.

Suppose `sum` adds up the cells and saves the total. In the first example, `C3` would hold 7. Then `A1` becomes 10, and `C3` still says 7. On `trap-formula-follows-cells` that mistake returns 3, but the answer is 8.

So a cell keeps one of two things: a plain number, or the names its formula adds. A range is spread out into its cells first. A cell named twice is kept twice, because it counts twice.

Reading a plain cell returns its number. Reading a formula adds up the cells it names. The picture below runs the first example this way. Watch what `C3` keeps when `A1` changes.

<figure data-figure="follow"></figure>

A named cell may hold a formula too. Then it is read in the same way, by a call of the same function. This is recursion. It always ends, because every formula names only cells in rows above it.

The answers are right, but the work can explode. The next picture reads a formula whose cells are formulas. Watch the orange boxes: they were already worked out in the same read.

<figure data-figure="again"></figure>

A formula can name the cell above it three times. Then each row triples the work. With 26 rows, one read makes over a trillion calls. That is O(3^H) time per read, where `H` is the height. The cells take O(H × W) space, where `W` is the number of columns. The recursion is never deeper than `H`.

## Keep formulas as named cells, work each cell out once per read

Nothing on the sheet changes while one read is running. So a cell worked out once in a read has the same value for the rest of it.

Keep each value the first time it is found, in a map from cell to value. Look there before opening a formula. Such a map of answers is called a memo. The picture below makes the same two reads as before.

<figure data-figure="once"></figure>

The second `A2` is found in the memo, so the tree under it is gone. The savings grow with every row.

### Why each read needs a new memo

Between two reads, a `set` may change any cell. In the picture, `A1` goes from 2 to 3. A memo kept from the first read would still say 2, and `A3` would come out as 8, not 12.

We could keep the memo and clear out only what a change affects. That needs a record of which formulas use each cell. With at most 1000 calls on a small sheet, a new memo is simpler and fast enough.

One more trap is in `set`: it must remove the old formula. On `set-replaces-formula`, a cell that keeps both returns 4, but the answer is 9.

### Cost

A read works out each cell at most once, and a formula names at most three cells. The sheet has `H × W` cells, 676 at most, so a read takes O(H × W) time. A `sum` also stores its names and then reads, so it costs the same. A `set` changes one cell. The sheet and the memo take O(H × W) space.
