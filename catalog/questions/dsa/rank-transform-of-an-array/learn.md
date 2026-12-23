## Pattern

Sort the distinct values, then replace each number with its value's place in line.

## Key insight

A rank is one more than the count of distinct smaller values. Once the distinct values are sorted, all of those stand before a value, so its place in line is its rank.

## Questions that lead there

1. Show `question`. Which number gets rank 1? Does it matter that it appears twice?
2. What has to be counted to find the rank of 15?
3. How would you find every rank with no cleverness at all? Show `count-below`, then step through it.
4. In the first step, three numbers are smaller than 15. Why does the set hold only two? What if repeats counted too? Show `count-repeats`, then step through it.
5. How many comparisons is that for 100,000 numbers?
6. What did we search for again and again? How could the values be arranged so that no search is needed?
7. Show `number-values`, then step through it. Where are all the values smaller than 15 now?
8. The ranks are known. How do we answer in the order of the original list? Show `look-up`, then step through it.

## Traps

- **Counting repeats.** Ask: "How many numbers are smaller than 6 in `5, 5, 6`? How many distinct values?" Let them run `tie-skips-rank`.
- **Numbering every element of the sorted list.** Ask: "What rank does the second 8 get?" Let them run `all-same`.
- **Returning the ranks in sorted order.** Ask which list the answer has to line up with. Let them run `falling`.
- **An empty list.** Ask what comes back when there is nothing to rank. Let them run `example-3`.

## Prerequisites

- Sorting a list of numbers.
- A set, which keeps each value once.
- Looking up a value in a map.
