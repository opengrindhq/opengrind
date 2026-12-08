Four points form a parallelogram. You are given three of its corners. Point A and point C are opposite corners, so they form one diagonal. Point B is a corner of the other diagonal, so B is opposite the missing corner D.

Return the coordinates of D as a list [x, y]. The answer is always unique. The given points may coincide or lie on one line; D is still the point that makes the two diagonals share the same center, so `D = A + C - B`, even when the resulting shape is flat.

The input gives six integers x1, y1, x2, y2, x3, y3, where A = (x1, y1), B = (x2, y2) and C = (x3, y3).

## Constraints

- `-10^9 <= x1, y1, x2, y2, x3, y3 <= 10^9`
- The coordinates of D can lie outside that range, up to `3*10^9` in absolute value, so use 64-bit integers.
