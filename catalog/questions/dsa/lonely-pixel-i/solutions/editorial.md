## Scan the row and column of each black pixel

Take each black pixel in turn. Look along its row for another black pixel, then along its column. If neither search finds one, the pixel is lonely. This is correct, and simple to read.

Each check can read a whole row and a whole column, about 1,000 cells for a 500 by 500 picture, and it runs for every black pixel. The worst case is therefore O(mn(m + n)) time, but at these limits it often stops early: a dense picture usually shows another black pixel in a row within a few cells. That makes the scan fine on random pictures here. The scan needs no extra space: O(1).

## Count black pixels per row and per column

A pixel is lonely exactly when its row holds one black pixel and its column holds one black pixel: the pixel itself. So count the black pixels in each row and in each column with one pass over the picture.

Then make a second pass. For each black pixel, check its two counts. If both are one, count it.

On the first example, the picture rows are `W B W`, `B B W` and `W W B`. Row counts are 1, 2 and 1. Column counts are 1, 2 and 1. The black pixel in the bottom right corner has both counts equal to one, so it is lonely. The other three each have a count of two somewhere, so the answer is 1.

Two passes over the grid make O(mn) time, and the two count arrays take O(m + n) space.
