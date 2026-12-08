## Pattern

Put the values in order, then replace each one with its place in that order.

## Key insight

Equal values must share a rank, and no rank can be skipped. If you number the distinct values in sorted order, each one's number is its rank. You then only need to look up each element's number.

## Questions that lead there

1. Which number in the list gets rank 1?
2. What rank does a number get if one other number is smaller than it?
3. If the list holds `5, 5, 6`, what should the rank of 6 be, and why?
4. Suppose you knew the rank of every distinct value. How would you build the answer?
5. What order would you put the distinct values in so that the ranks come out right?

## Traps

- **Skipping after ties.** Ask: "How many numbers are smaller than 6 in that list? How many distinct numbers?" Let them run `tie-skips-rank`.
- **An empty list.** Ask: "What should happen when there is nothing to rank?" Let them run `example-3`.
- **Negative numbers.** Ask: "Where does -7 go compared with 0?" Let them run `negatives-repeat`.

## Prerequisites

- Sorting a list of numbers.
- Looking up a value in a dictionary or map.
