## Sort, then drop the two ends

Sorting puts the lowest salary first and the highest last, whatever order the list came in. Drop those two and average the rest. The sort takes O(n log n) time and O(n) space for the sorted copy. Correct, and easy to write, but more work than the question needs.

## Track the total, the lowest and the highest in one pass

The average only needs three facts about the list: its total, its lowest salary and its highest salary. Read the list once and keep all three. At the end, subtract the lowest and the highest from the total. What is left is the sum of the salaries that count. There are `n - 2` of them, so divide by that.

Take the first example, `5000, 1200, 8800, 3000, 2600`:

| Step | Total | Lowest | Highest |
|---|---|---|---|
| Start with 5000 | 5000 | 5000 | 5000 |
| Add 1200 | 6200 | 1200 | 5000 |
| Add 8800 | 15000 | 1200 | 8800 |
| Add 3000 | 18000 | 1200 | 8800 |
| Add 2600 | 20600 | 1200 | 8800 |

Then 20600 - 1200 - 8800 = 10600. Divide by 5 - 2 = 3 to get 3533.33.

Time is O(n) and space is O(1), since only three numbers are kept.
