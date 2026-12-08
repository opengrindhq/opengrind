## Pattern

Answer many queries about a collection by sorting it once, then working with running totals.

## Key insight

After sorting, the values at most a query are always a front part of the list. A running total over that list gives the sum of any front part in one lookup, so each query only needs to find where its front part ends.

## Questions that lead there

1. Scanning the whole array for one query is fine. How many scans would 100,000 queries need?
2. If the values were in order, which ones would count for a query?
3. Where does the run of counted values end in the sorted list?
4. Could you know the sum of a front part without adding it again?
5. How would you find where the run ends quickly?

## Traps

- **Strict comparison.** Ask whether a value equal to the query is at most it. Let them run `equal-run-trap`.
- **Reordering the queries.** Ask which query each answer belongs to after sorting. Let them run `query-order-trap`.
- **Assuming sorted input.** Ask what happens when a large value comes before a small one. Let them run `unsorted-mix`.
- **Big sums.** Totals can pass the 32-bit range. Check with `limit-overflow`.

## Prerequisites

- Sorting a list and reading it in order.
- Running totals over a list.
- Searching a sorted list for a boundary.
