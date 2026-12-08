## Sort both lists and pair them in order

Sort the seats from left to right, and sort the students the same way. Then pair the first seat with the first student, the second seat with the second student, and so on. The answer is the sum of the distances between each pair.

Why this is best: take any two students whose paths cross, so that each walks past the other's seat. Swapping their seats so the paths no longer cross never makes the total larger. Repeating that swap removes every crossing, and the pairing left over is the sorted one.

On the first example, `seats = [6, 2, 9]` and `students = [4, 1, 8]`:

| Position | Seat (sorted) | Student (sorted) | Distance |
|---|---|---|---|
| 0 | 2 | 1 | 1 |
| 1 | 6 | 4 | 2 |
| 2 | 9 | 8 | 1 |

The total is 1 + 2 + 1 = 4.

Sorting takes O(n log n) time. The walk over the pairs takes O(n). The sorted copies take O(n) space.
