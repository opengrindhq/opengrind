## Sort, then read the odd ones out

Sort the list. Pairs now sit side by side, so walk through it two places at a time: if the value matches its neighbour, skip both; if it doesn't, it's a single. O(n log n) time for the sort, O(n) space for the sorted copy. At 30,000 numbers this is comfortably fast.

## Count each value in a hash map

Count every value, then return the ones counted once. O(n) time, O(n) space, because the map holds a count for every distinct value.

## Pairs cancel, then split on a bit

Exclusive-or every number together. Equal numbers cancel, so the total is the two singles combined. Since they are different, the total has at least one set bit, and that bit is where they differ. Take the lowest set bit, then exclusive-or only the numbers that have it. Each pair lands in one group and cancels, so that group's result is one single. The other single is the total with that one removed.

On the first example, `nums = [4, 1, 2, 1, 2, 9]`: the total is 4 ^ 9 = 13, binary 1101. Its lowest set bit is 1. The numbers with that bit are 1, 1 and 9, which exclusive-or to 9. The other single is 13 ^ 9 = 4. The answer is `[9, 4]`.

This takes one pass for the total and one for the split: O(n) time, O(1) space.
