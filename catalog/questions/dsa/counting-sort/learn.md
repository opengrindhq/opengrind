## Pattern

A counting-based sort. When the values are integers in a small known range, count them instead of comparing them.

## Key insight

If every value lies in a range of size k, a counter per possible value gives the whole answer. Walking the counters in order gives the sorted list in time proportional to n plus k, with no comparisons between elements.

## Questions that lead there

1. How many pairs would a comparison sort have to check for 5,000 values?
2. What is the smallest and largest value you could see? How many distinct values does that allow?
3. If you had one counter per possible value, what would you do with each element?
4. A value like -10 cannot be a list index. How could you move every value so they all fit?
5. Once you have the counts, how do you turn them back into a sorted list?

## Traps

- **Using the raw value as an index.** Ask what happens to a negative value. Let them run `negative-order-trap`.
- **Sorting the counted values as text.** Ask whether 12 should come before 3. Let them run `string-order-trap`.
- **Writing each value once.** Ask how many copies of 4 should come out of five 4s. Let them run `all-equal-run`.

## Prerequisites

- Arrays and index arithmetic.
- The idea of a running count over a range of values.
