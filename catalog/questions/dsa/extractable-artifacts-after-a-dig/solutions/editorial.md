## Scan the dig list for every cell

The rule is easy: an artifact comes out when all its cells are dug. The digs, though, arrive in any order, and nothing in the list says which artifact a dig belongs to.

So start from the artifacts. The two corners give the ranges: rows `r1` to `r2` and columns `c1` to `c2`, both ends included. Go through those cells one by one, and search the dig list for each.

One missing cell is enough to keep an artifact buried, so stop there. If no cell is missing, count the artifact.

The picture below runs the third example. Artifact C covers four cells, and one of them was never dug. Watch how far down the list each search goes.

<figure data-figure="scan-digs"></figure>

The answer is right, but the table fills up. Every search starts again at the top of the list. A cell that was never dug is the worst case, because only the whole list can prove it.

With 100,000 artifacts and 100,000 digs, that can mean 10 billion comparisons. The time is O(A × D), where `A` is the number of artifacts and `D` the number of digs. It takes O(1) extra space.

## Put the dug cells in a hash set

Every search asks the same question: is this cell dug? The order of the digs doesn't matter, and neither does a dig's position in the list. We only need yes or no.

A hash set answers exactly that. Put every dug cell in it once, keyed by its row and column. Then each check is one lookup, however many digs there are.

The picture below asks about the same cells again. Watch the table: one lookup takes the place of each long search.

<figure data-figure="one-lookup"></figure>

A pair `(r, c)` works as the key in Python. In the other languages we turn it into one number, `r * n + c`. Since `c` is always below `n`, no two cells get the same number.

### Why it's right

The set holds every dug cell and nothing else, so each lookup is true to the site. An artifact is counted only when none of its cells is missing, which is the rule itself. No two artifacts share a cell, so each can be judged alone.

### The corners are not enough

The input names two cells of each artifact, so it is tempting to check only those. The picture below does that on the same example.

<figure data-figure="corners-only"></figure>

It counts C, whose cell at row 2, column 1 is still covered. The test `corners-trap` catches the same mistake with a single square artifact.

### Cost

Building the set takes one insert for each dig. Each artifact then needs at most 4 lookups. That is O(A + D) time on average, and O(D) space for the set.
