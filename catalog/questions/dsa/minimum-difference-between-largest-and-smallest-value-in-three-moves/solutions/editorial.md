## Try every three to change

Choose any three positions to change. A changed value can be set to any number, so it can always land inside the range of the values you keep. That means the gap depends only on the values left alone. Try every choice, measure the gap of what is left, and keep the smallest.

This is correct, but there are about n³/6 choices and each one scans the list, so the time is O(n^4). A list of 100,000 values is far too slow for it.

## Sort, then compare four blocks

Sort the values. Three moves remove some values from the bottom and the rest from the top. So the values you keep form one unbroken block of n − 3 values in sorted order.

There are only four ways to split three removals between the bottom and the top: 0 and 3, 1 and 2, 2 and 1, or 3 and 0. For each split, the gap is the last kept value minus the first. Keep the smallest of the four. Lists of four or fewer values give 0, since every value can change.

Sorting costs O(n log n) and the four checks cost O(1). The total is O(n log n) time and O(n) space for the sorted copy.

Walk through `[7, 1, 9, 4, 12]`. Sorted, it is `[1, 4, 7, 9, 12]`, and n is 5, so each kept block holds 2 values:

| Taken from bottom | Taken from top | Kept | Gap |
|---|---|---|---|
| 0 | 3 | 1, 4 | 3 |
| 1 | 2 | 4, 7 | 3 |
| 2 | 1 | 7, 9 | 2 |
| 3 | 0 | 9, 12 | 3 |

The smallest gap is 2.
