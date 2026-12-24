## Grow a square from each corner

A row of ones is easy to spot. A square needs ones in every row and every column at once. We don't know where the largest one sits, or how big it is.

Every square has one top-left cell. So take each cell in turn and grow a square from it: side 1, then side 2, then side 3. Stop at the first one that holds a `0` or would leave the grid. A bigger square from the same cell would hold the same `0`, or leave the grid too.

The picture below does this on the first example. The second grid keeps the largest side found from each cell.

<figure data-figure="every-corner"></figure>

It is correct, because every cell gets its turn. But each side reads all the cells of the smaller sides again. For `m` rows and `n` columns that is O(m · n · min(m, n)³) time and O(1) space. A 300 by 300 grid of ones takes about 80 billion reads, which is far too slow.

## Build the answer cell by cell

Name each square by its bottom-right cell instead. We say the square ends there. By the time we reach that cell, the cells above it and to its left are finished. We can use what we learned there.

Three neighbours matter: the cell above, the cell to the left, and the diagonal one, up and left. The picture below shows how they decide the last cell of the first example.

<figure data-figure="three-squares"></figure>

So give every cell a number: the side of the largest square of ones that ends there.

- A `0` gets 0, because no square of ones ends at it.
- A `1` gets one more than the smallest of its three neighbours. A neighbour outside the grid counts as 0.

The picture below fills the numbers in, row by row. The blue neighbours hold the smallest number, and they decide the new one.

<figure data-figure="walk"></figure>

The largest number is 2, so the area is 2 × 2 = 4. Filling a table from answers already worked out is called dynamic programming.

### Why the smallest is right

Call the smallest neighbour `s`. A square of side `s + 2` ending here would hold a square of side `s + 1` ending at every neighbour. One neighbour doesn't have that, so `s + 1` is the most possible.

It is always reached. Squares of side `s` end at all three neighbours, and together with this cell they cover a square of side `s + 1`.

### The trap

It is tempting to read only the cell above and the cell to the left. The picture below runs that on a 3 by 3 grid with a `0` in the top-left corner. Watch the step where the claimed square first covers the zero.

<figure data-figure="without-diagonal"></figure>

The cells above and to the left never see the far corner of the square. Only the diagonal neighbour does.

### The cost

Each cell reads three numbers and writes one, so this is O(m · n) time. A cell only looks at its own row and the row above, so the code keeps two rows, `previous` and `current`. That is O(n) space.
