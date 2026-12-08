## Count in one pass

Walk the list once. Add one to `positives` for each value above zero, and one to `negatives` for each value below zero. Return the larger count.

Every value is read once, so this is O(n) time and O(1) space. At 2,000 values it is quick enough. It never uses the fact that the list is sorted, though.

## Find the two boundaries

The list is sorted, so the negatives come first, then any zeros, then the positives. Two searches by halving find the edges:

- The first position holding zero or more. Everything before it is negative, so that index is the number of negatives.
- The first position holding a value above zero. Everything from there on is positive, so the number of positives is the length minus that index.

Each search halves the range until it finds its edge. That makes the whole thing O(log n) time and O(1) space.

Walk through `[-9, -4, 0, 0, 3]`. The first value of zero or more is at index 2, so there are 2 negatives. The first value above zero is at index 4, so there is 5 - 4 = 1 positive. The larger count is 2.

The zeros sit between the two edges and are counted on neither side.
