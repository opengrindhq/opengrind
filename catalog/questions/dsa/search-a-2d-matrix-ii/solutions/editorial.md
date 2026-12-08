## Check every cell

Look at each value and stop as soon as one equals the target. At the largest size there are at most 90,000 cells, so this is fast enough here, and it is the simplest correct answer. It takes O(m * n) time and O(1) space. The sorted order is never used.

## Binary search each row

Every row is sorted, so a binary search can check one row in O(log n). Doing that for all m rows gives O(m log n) time and O(1) space. It is correct, but it ignores the sorted columns.

## Walk from the top right corner

Start at the top right cell. Take the first example, where the target is 11. The top right value is 14. It is bigger than 11, and every value below it in that column is bigger still, so the column is out. Move left, to 9. That is smaller than 11, and every value to its left in that row is smaller still, so the row is out. Move down, to 9 again. Still smaller, so move down to 13. This time it is bigger, so move left to 8. That is smaller, so move down to 11. Found.

Each comparison throws away one row or one column, and there are only m + n of them. So the walk takes at most m + n steps: O(m + n) time, O(1) space.
