## Flip every cell

A flip changes a whole line, and a count asks about a whole line. Lines cross, so each flip also changes one cell in every line that crosses it.

The simplest way is to do what the queries say. Build the grid. For a flip, turn over every cell in the line. For a count, read every cell in the line.

The picture below runs the fourth example. Watch what the first column flip does to the cell in row 2, which was already 1.

<figure data-figure="flip-cells"></figure>

It is correct, but too slow. With 100,000 rows and columns, one query can walk 100,000 cells, and there are 100,000 queries. The grid alone would hold 10 billion cells. The time is O(mn + q(m + n)) for `q` queries, and the space is O(mn).

## Keep one bit per line

Flip a row twice and it looks as if nothing happened. So for each line we only need to know whether it was flipped an odd or an even number of times. That is one bit: 1 for odd, 0 for even. Odd or even is called **parity**.

Now look at one cell. Only two lines pass through it, its row and its column. If both bits are 0, each line's flips cancel out and the cell is 0. If both are 1, the row and the column cancel each other, and it is 0 again. If just one is 1, the cell is 1.

**A cell is 0 exactly when its row's bit and its column's bit are the same.**

So the grid never has to exist. A flip changes one bit. A count compares its line's bit with the bit of every line that crosses it. In the picture below, each cell shows its two bits. The green cells are the same as in the real grid at every step.

<figure data-figure="two-bits"></figure>

The space drops to O(m + n), and a flip takes constant time. But a count still reads up to 100,000 bits, so 100,000 counts are too slow.

## Keep running counts of the bits

A count doesn't care which crossing lines match, only how many. So keep that number ready: how many columns have bit 1, and how many rows do.

To count the zeros in a row, look at the row's own bit:

- **Bit 1:** its zeros are in the columns with bit 1. The answer is the column count.
- **Bit 0:** its zeros are in the other columns. The answer is `n` minus the column count.

A column works the same way, with the row count and `m`. A flip changes one bit, then adds 1 to its count if the bit became 1, or takes 1 away if it became 0.

Watch the two counts below the bits. They count the orange bits, the ones that are 1. The dots are cells that are never built.

<figure data-figure="two-counts"></figure>

### Why it is correct

After every flip, each count is still the true number of 1 bits, because one bit changed and the count moved by one with it. Each crossing line's bit is either 0 or 1. So the matching lines are exactly the ones counted, or exactly the rest.

### The near misses

- **Counting flips instead of keeping a bit.** On `double-flip-row`, row 2 is flipped twice. Taking two flips away from 3 cells gives 1, but the row is all zeros again, so the answer is 3.
- **Adding to the count on every flip.** On `repeated-flips-cancel`, row 1 is flipped three times. The count reaches 3 in a grid of 2 rows, and the answer comes out as -1 instead of 1.
- **Ignoring the line's own bit.** On `crossing-flips`, row 1 and column 1 are both flipped. Always using `n` minus the column count gives 2 for row 1. The answer is 1.

### Cost

Each query reads or changes one bit and one count, which is constant work. Setting up the bits takes `m + n` steps. The time is O(m + n + q), and the bits take O(m + n) space.
