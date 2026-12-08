## Try every sequence of cuts

Make the cuts one at a time, as the statement describes. For the first cut, try every horizontal position and every vertical position. Keep only the cuts whose cut-off part holds an apple. Repeat on what is left, until k - 1 cuts are made. Count the sequences that end with every piece holding an apple.

This is correct, but each cut multiplies the number of choices by up to 98. It only works for a small grid and small k. Time grows exponentially with k, and space is O(k).

## Table of ways for each corner

Once the top rows and left columns are cut away, what remains is a smaller piece in the bottom-right corner. The number of ways to finish from a corner depends only on where that corner starts and how many pieces are still to make.

Let dp[p][r][c] be the number of ways to cut the corner starting at row r and column c into p pieces. With one piece left, the answer is 1 when the corner holds an apple, and 0 otherwise. With more pieces, add up every cut that could come next. A horizontal cut at row x is allowed when the strip above it holds an apple, and it leads to dp[p - 1][x][c]. A vertical cut is handled the same way.

A 2D prefix sum of apples tests any strip in constant time. Fill the table for one piece first, then two, up to k, and reduce each entry modulo 10^9 + 7. The answer is dp[k][0][0]. Time is O(k * rows * cols * (rows + cols)) and space is O(k * rows * cols).

## Walkthrough

Take the grid ["A.", "A."] with k = 2. The vertical cut leaves the right column, which is empty, so it fails. The horizontal cut between the two rows leaves an apple on each side, so it works. The table gives 1 for that single cut, and the answer is 1.
