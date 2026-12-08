## Pattern

Order the values, drop a fixed share from each end, and average what is kept.

## Key insight

Only the values at the two ends of the order are removed. To find them, the values must be in order, and the number removed at each end depends only on the length of the array.

## Questions that lead there

1. What must the values be in order before you can remove the smallest and largest?
2. How many values is 5% of the array? Does that depend on the values or only on the length?
3. If the values are in order, which positions are the ones you keep?
4. Does the array have to stay unchanged? What would a copy protect?
5. After you drop the ends, how many values are left, and what do you divide the sum by?

## Traps

- **Trimming by position.** Ask: "What if the largest value sits in the middle of the list?" Let them run `unsorted-trap`.
- **Dropping only one from each end.** Ask: "Is 5% of 40 values just one value?" Let them run `two-each-end-trap`.
- **Dividing by the full length.** Ask: "How many values are left after you drop the ends?" Let them run `all-equal-twenty`.

## Prerequisites

- Sorting a list of numbers.
- Integer division, and what a mean is.
