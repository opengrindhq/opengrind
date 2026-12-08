## Sort it all

Copy every value into one list and sort it. With n at most 100 there are at most 10,000 values, so this runs well within the limit. It takes O(n^2 log n) time and O(n^2) extra space for the copy. It is a fine answer, but it ignores the fact that the rows are already sorted.

## Merge the rows with a heap

Every row is sorted, so the answer is a merge of n sorted lists. The smallest value not yet output is always the front value of some row. Keep a min-heap holding one entry per row: that row's current value, along with its row and column. Pop the smallest entry, add its value to the answer, and push the next value from the same row, if the row has one left.

Each value is pushed once and popped once. Every heap step costs O(log n), because the heap never holds more than n entries. The total time is O(n^2 log n), and the extra space is O(n), not counting the answer.

Walkthrough on the first example, `mat = [[2,6,9],[3,7,10],[5,8,11]]`:

- The heap starts with 2 (row 0), 3 (row 1) and 5 (row 2). Pop 2 and push 6 from row 0.
- Pop 3 and push 7 from row 1. Pop 5 and push 8 from row 2.
- Pop 6 and push 9. Pop 7 and push 10. Pop 8 and push 11.
- The heap now holds 9, 10 and 11, and drains in that order.

The output is 2, 3, 5, 6, 7, 8, 9, 10, 11.

Reading the rows in order would give 2, 6, 9, 3, and so on, which is wrong because the 3 in row 1 must come before the 6.
