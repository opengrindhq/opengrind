## Try each value from the smallest up

Start at 1. For each value x, count the grid cells that hold something at most x. Row i holds i, 2i, 3i and so on, so it has min(n, x // i) cells at most x. The first x whose count reaches k is the answer.

This is correct, but slow. The answer can be as large as m × n, and each value costs a pass over all m rows. That is O(m × answer) time and O(1) space.

## Binary search on the value

The count of cells at most x never drops as x grows. So the answer is the smallest x whose count reaches k, and that can be found by halving a range.

Search from 1 to m × n. At each mid, sum min(n, mid // i) over the rows. If the count reaches k, the answer is mid or lower; otherwise it is higher. That is O(m log(m × n)) time and O(1) space.

Walk through the first example, m = 4, n = 5, k = 9, which has the range 1 to 20:

| Range | Mid | Count at most mid | Count reaches 9? | New range |
|---|---|---|---|---|
| 1 to 20 | 10 | 5 + 5 + 3 + 2 = 15 | yes | 1 to 10 |
| 1 to 10 | 5 | 5 + 2 + 1 + 1 = 9 | yes | 1 to 5 |
| 1 to 5 | 3 | 3 + 1 + 1 + 0 = 5 | no | 4 to 5 |
| 4 to 5 | 4 | 4 + 2 + 1 + 1 = 8 | no | 5 to 5 |

The range is now 5 to 5, so the answer is 5.
