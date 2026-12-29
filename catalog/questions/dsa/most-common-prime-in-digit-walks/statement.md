You are given a grid of digits with `m` rows and `n` columns. Every digit is from 1 to 9.

A walk starts on any cell and moves in a straight line, one cell at a time. It goes left, right, up, down or along one of the four diagonals. It never turns, and it ends at the edge of the grid.

A walk makes one number at each cell it reaches: the digits read so far, in the order they were read. The starting cell makes a number of one digit. In the picture, the walk that starts on the bottom left 6 and goes right makes 6, then 63, then 637.

<figure data-figure="question"></figure>

Take the walks from every cell in all eight directions, and look at every number they make. If different walks make the same number, count it once for each of them.

Return the prime greater than 10 that is made most often. If several primes tie, return the largest of them. If no prime greater than 10 is made, return -1.

## Constraints

- `m == mat.length`
- `n == mat[i].length`
- `1 <= m, n <= 6`
- `1 <= mat[i][j] <= 9`
