## Compute every entry from a formula

The rule tells you how to get an entry from the row above. But you are given no rows, only a count. Can we fill an entry without the row above it?

We can, because the triangle counts something. Number the rows and positions from 0. The entry in row `i`, position `j` is the number of ways to choose `j` items from `i`. This is the binomial coefficient, written C(i, j).

The picture below shows why it fits. It lists every way to choose 2 items from 4. Each choice either takes the last item or leaves it out. Those two counts are the two entries above.

<figure data-figure="choices"></figure>

The ends fit too. There is one way to choose nothing, and one way to choose everything.

So fill each cell from the formula, one row at a time. Watch the grey rows in the picture: nothing ever reads them again.

<figure data-figure="formula"></figure>

Python's `comb` gives the number directly. The other languages multiply and divide in a short loop. Multiplying first keeps every division exact.

This is correct, but every entry starts from scratch, with up to about `n / 2` multiplications for `n` rows. About `n² / 2` entries make that O(n³) time. The answer itself takes O(n²) space.

## Build each row from the row above

By the time we reach a row, the row above holds every number it needs. So don't calculate an entry from scratch. Add two numbers that are already there.

Start each row as all 1s, one longer than the row above. That settles both ends. Then write each entry between them: `rows[i - 1][j - 1] + rows[i - 1][j]`. The picture leaves an entry blank until its sum is written over that starting 1.

Step through five rows. Each purple entry adds the blue one straight above and the orange one before it.

<figure data-figure="from-above"></figure>

Building later answers from finished smaller ones is dynamic programming, in one of its simplest forms.

### Why it's correct

The ends are 1 by definition. Every other entry adds two entries of a finished row. If that row is right, the new one is right too. The top row is right, so all of them are.

Rows 0 and 1 need no special case. They have nothing between their ends, so the inner loop doesn't run.

### The trap: one list written over

It is tempting to keep one list and update it from left to right. It works for three rows, then fails when `num_rows = 4`. The picture shows that run from the third row on. Watch what the last step reads.

<figure data-figure="written-over"></figure>

The row should be `[1, 3, 3, 1]`, but position 2 comes out as 4. Its left neighbour had already changed. Reading from the row above, which nobody writes to, avoids this. So does updating the list from right to left, since each left neighbour is then still old.

### Cost

There are about `n² / 2` entries, and each takes one addition at most. That is O(n²) time. The answer holds all of them, so the space is O(n²). No approach can be faster in general, because writing the answer alone takes that long.
