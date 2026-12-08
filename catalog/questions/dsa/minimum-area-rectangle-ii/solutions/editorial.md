## Pair up diagonals by midpoint and length

Every rectangle has two diagonals. They cross at the same middle point, and they have the same length. So if two different pairs of points share a middle point and a squared length, their four endpoints are the corners of a rectangle, and the two pairs are its diagonals.

The code tries every pair of points and stores it in a dictionary. The key is the sum of the two x values, the sum of the two y values, and the squared length. Sums are used instead of halves of the middle point, so every value stays a whole number. When a new pair lands in a key that already holds a pair, the two diagonal vectors give the area: half the absolute cross product of the two vectors. The smallest such area is the answer.

It is correct because each rectangle has exactly one pair of diagonals, and both share the same key, so the rectangle is found when its second diagonal is added. Two distinct pairs with the same middle and length always form a rectangle, so no false rectangles appear. Time is `O(n^3)` in the worst case, because a group can hold many pairs, and space is `O(n^2)` for the stored pairs.

On the first example, `points = [[0, 0], [4, 0], [0, 3], [4, 3], [10, 10]]`, there are 10 pairs. Most keys are unique. The pair [0, 0] to [4, 3] is stored first, with key (4, 3, 25) and vector (4, 3). Later, the pair [4, 0] to [0, 3] reaches the same key, because its sums are also (4, 3) and its squared length is 16 + 9 = 25.

| Step | Pair | Key | Action |
|---|---|---|---|
| 1 | [0, 0] to [4, 3] | (4, 3, 25) | Store vector (4, 3) |
| 2 | [4, 0] to [0, 3] | (4, 3, 25) | Match: vectors (4, 3) and (-4, 3) |
| 3 | Area | | Half of \|4 × 3 − 3 × (-4)\| = 12 |

All other pairs have keys that match nothing, so the smallest area is 12.0.
