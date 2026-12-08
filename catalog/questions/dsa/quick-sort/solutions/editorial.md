## Quick sort, smaller side first

A pass takes the rightmost value of a piece as the pivot and scans the rest of the piece from left to right. Every value smaller than the pivot is swapped toward the left end, and a boundary `i` marks where those smaller values stop. The pivot is then swapped into position `i`. Nothing to its left is larger, and nothing to its right is smaller, so the pivot is in its final place.

Only the two sides of the pivot still need sorting. Recurse into the smaller side and loop over the larger one.

On the first example, `[9, 4, 7, 1]`:

| Pass | Piece | Pivot | After the pass |
|---|---|---|---|
| 1 | 9, 4, 7, 1 | 1 | 1, 4, 7, 9: pivot at position 0 |
| 2 | 4, 7, 9 | 9 | 4, 7, 9: pivot at position 3 |
| 3 | 4, 7 | 7 | 4, 7: pivot at position 2 |

After pass 3 only the value 4 is left, and a single value needs no work. The answer is 1, 4, 7, 9.

Each pass costs the length of its piece. On random input the pieces roughly halve, so the total is O(n log n) time. On input already in order, the pivot is always the largest value, so each pass removes one value: O(n^2) time. The recursion goes only into the smaller side, and each call gets at most half the piece, so the depth is at most log2 n: O(log n) space.

Recursing into both sides instead would be just as correct, but on input already in order the calls go as deep as the array is long.
