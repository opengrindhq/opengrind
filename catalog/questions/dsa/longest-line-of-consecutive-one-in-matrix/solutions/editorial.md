## Walk out from every one

A line can run in four directions, and it can start at any cell that holds a `1`. We don't know which cell starts the longest one.

The simplest way is to try them all. From each `1`, walk out across, down, down-right and down-left. Count ones until the walk meets a `0` or leaves the matrix, and keep the largest count.

The picture below does this on the fourth example. The purple cell is the start, and the blue ones are what its walks reach. The same ones turn blue again and again.

<figure data-figure="every-walk"></figure>

It is correct, because every line is counted in full by the walk from its first cell.

But a walk can be as long as the matrix. In a single row of 10,000 ones, the walks along the row add up to about 50 million steps. For an `m` by `n` matrix that is O(mn · max(m, n)) time. The space is O(1), since we keep only four lengths and the best.

## Run tables

The walks repeat work because each one forgets what the others counted. So turn the question round. Ask how long the line is that **ends** at each cell, not the one that starts there.

If a cell holds a `1`, the line that ends there is one longer than the line that ended at the cell just before it. The picture below shows this on one diagonal, then the cell to look at for each direction.

<figure data-figure="one-longer"></figure>

So keep four tables the size of the matrix, one for each direction. For each cell:

- If it holds a `0`, no line ends there, and its four lengths stay 0.
- If it holds a `1`, each length is the neighbour's length plus 1. With no neighbour inside the matrix, it is 1.

Go row by row, left to right. The neighbour is then always to the left or in the row above, so its length is ready. Building each answer from smaller ones already worked out is called dynamic programming.

The code fills all four tables in one pass. To keep the pictures small, the first shows across and down. Blue is the neighbour being read.

<figure data-figure="fill-straight"></figure>

The second shows the two diagonals in the same pass. Watch the main diagonal grow from 1 to 2 to 3, with one look back each time.

<figure data-figure="fill-diagonal"></figure>

### Why nothing is missed

Every line has a last cell. When we reach that cell, its length in that direction is the whole line. So the largest number in the four tables is the answer.

The two diagonals are easy to get wrong. Leave out down-left, and the test `anti-diagonal-4` returns 1, but the answer is 4.

The edges matter too. In Python, column `-1` is the last column, so a missing edge check gives no error. The first column then adds to a line from the far side of the matrix. On `mat = [[0, 0, 1], [1, 0, 0]]` that mistake returns 2, but the answer is 1.

### Cost

Each cell does the same small amount of work in four tables, so this is O(mn) time. The four tables take O(mn) space.

Each row reads only itself and the row above. So we could keep just two rows of each table, which is O(n) space. The code keeps the full tables because they are easier to follow.
