## Simulate the grid

Start with a grid of zeros. For each pick, add 1 to every cell in its row, then add 1 to every cell in its column. When all picks are done, count the cells that are odd. This is the most direct reading of the rules. It takes O(k × (m + n)) time for the picks and O(m × n) time to count, where k is the number of picks, and it needs O(m × n) space for the grid. With m and n at most 50, it is small.

## Count the picks per row and column

Each cell's final value is simply the number of picks on its row plus the number of picks on its column. A cell gets 1 from every pick on its row, and 1 from every pick on its column. The order of the picks does not matter.

Only the parity of each count decides whether a cell is odd. A cell is odd exactly when one of its two counts is odd and the other is even. So the answer is the number of odd rows times the number of even columns, plus the number of even rows times the number of odd columns.

Walk through the first example, with m = 3, n = 3 and picks `[0, 0]` and `[2, 1]`. The row counts are 1, 0, 1, so 2 rows are odd. The column counts are 1, 1, 0, so 2 columns are odd. The answer is 2 × (3 − 2) + (3 − 2) × 2 = 4.

Counting the picks takes O(k) time, and the two sums take O(m + n). The space is O(m + n).
