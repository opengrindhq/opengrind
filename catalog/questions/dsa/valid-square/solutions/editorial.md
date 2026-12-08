## Sort the six distances

Take the four points and measure all six pairs. Use the squared distance, `dx * dx + dy * dy`, so every value is a whole number and no square roots are needed.

Sort the six values. A square has four sides and two diagonals. The sides are the four shortest distances and they are all equal, and they must be above zero. The diagonals are the two longest, and each one's squared length is twice a side's squared length. So the check is: the first four values are equal and above zero, and the last two are equal to twice the first.

There are six pairs and one sort, so the time is O(1) and the space is O(1).

On example 2, with points `(2, 1)`, `(5, 1)`, `(5, 4)` and `(2, 5)`:

| Pair | Squared distance |
|---|---|
| (2,1) and (5,1) | 9 |
| (2,1) and (5,4) | 18 |
| (2,1) and (2,5) | 16 |
| (5,1) and (5,4) | 9 |
| (5,1) and (2,5) | 25 |
| (5,4) and (2,5) | 10 |

Sorted, the values are 9, 9, 10, 16, 18, 25. The first four are not equal, so the answer is `false`.
