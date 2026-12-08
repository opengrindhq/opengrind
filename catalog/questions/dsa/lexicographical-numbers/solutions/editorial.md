## Sort the digit strings

Write each number from 1 to n as text and sort the texts. Map back to integers. The sort does the work, at O(n log n) time and O(n) space. It is correct, but the statement asks for linear time.

## Depth-first walk of the digits

Think of each number as a node. Its children are ten times the number plus the digits 0 to 9, and each child above n is skipped. Walk the tree from 1 to 9, recording a node the first time it is reached. Visiting children in digit order lists the numbers alphabetically. Every number is visited once, so the time is O(n). The walk goes at most five levels deep, so the call stack is O(log n) space, not O(1).

## Step from each number to the next

Keep only the current number. If ten times it is at most n, that is the next number: it is the first child. If not, the number is a dead end. Back up by dividing by ten while the number ends in 9 or is at least n, then add one.

On the first example, `n = 15`:

| Step | Current | Ten times it | Next |
|---|---|---|---|
| 1 | 1 | 10 (fits) | 10 |
| 2 | 10 | 100 (too big) | 11 |
| 3 | 11 | too big | 12 |
| 4 | 12 | too big | 13 |
| 5 | 13 | too big | 14 |
| 6 | 14 | too big | 15 |
| 7 | 15 | too big; 15 is at least n | 1, then 2 |

Backing up removes a few digits at most, and most steps cost nothing extra, so the walk takes O(n) time in all and O(1) extra space.
