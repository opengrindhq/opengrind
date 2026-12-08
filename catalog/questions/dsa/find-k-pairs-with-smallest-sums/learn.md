## Pattern

Several sorted lists merged together, taking one item at a time from whichever front is smallest.

## Key insight

Within one row the sums only grow, so the smallest pair not yet taken is always at the front of some row. A small structure that hands back the smallest of those fronts gives the answers in order.

## Questions that lead there

1. Write the brute force out loud. How many pairs is that for 100,000 values in each list?
2. Fix one value of nums1. As you walk nums2 upward, what happens to the sums?
3. Once you have taken a pair from a row, which pair in that row could be next?
4. How many rows can be candidates at the same time?
5. What structure gives you the smallest of several candidates quickly, and lets you add one more?

## Traps

- **Starting from one row.** Ask: "Could a pair in a later row beat the end of this row?" Let them run `row-trap`.
- **Dropping repeats.** Ask whether a value that appears twice in a list makes two pairs. Let them run `repeated-pair`.
- **Forgetting the next pair.** Ask what happens to a row after its front pair is taken. Let them run `single-row`.

## Prerequisites

- Sorted lists, and why sorting lets you stop early.
- Min-heaps: push a value, pop the smallest.
- Counting pairs in a grid of two lists.
