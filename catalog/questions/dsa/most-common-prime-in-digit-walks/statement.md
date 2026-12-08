You are given a grid of digits with `m` rows and `n` columns. Every digit is from 1 to 9.

Pick any cell as a starting point, then walk away from it in a straight line. You may go left, right, up or down, or along any of the four diagonals, and each walk keeps that one direction the whole way. It stops at the edge of the grid, and it may stop earlier if you choose.

The digits along a walk build numbers. The starting cell's digit is the first number. After each further step, the digits read so far make the next number, so a walk over three cells makes three numbers. For example, the digits 4, 2 and 7 in order make 4, then 42, then 427.

Count every number that any walk makes, from every starting cell and in every direction. Each (start cell, direction, length) gives one number, and if the same value is made by several of them, it is counted once for each. Only the primes greater than 10 matter. Return the prime that appears most often among these numbers. If several primes are tied for the most appearances, return the largest of them. If no prime greater than 10 appears, return -1.

## Constraints

- `m == mat.length`
- `n == mat[i].length`
- `1 <= m, n <= 6`
- `1 <= mat[i][j] <= 9`
