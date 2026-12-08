## Pattern

A small set of candidates, each checked in one pass, and the cheapest one wins.

## Key insight

The shared number has to show on the first domino, so only its two halves are candidates. For each candidate, a domino that is not turned must already show it. Aiming at the top row, every domino whose top is not that number costs one turn. Aiming at the bottom row, every domino whose bottom is not that number does. The two counts can differ, so take the smaller.

## Questions that lead there

1. What must the shared number have in common with the first domino?
2. If you chose a number, what happens to a domino that shows neither half of it?
3. For a chosen number, how do you count the turns for the top row? For the bottom row?
4. Why can you take the cheaper of the two counts for a candidate?
5. How many candidates are there, and what does that do to the running time?

## Traps

- **Trying only the first top half.** Ask whether the bottom half of the first domino could be the shared number. Let them run `first-top-trap`.
- **Forgetting the feasibility check.** Ask what a domino that shows neither candidate does to the count. Let them run `no-common-value`.
- **Counting turns for one row only.** Ask whether the bottom row can be cheaper. Let them run `bottom-row-cheaper`.

## Prerequisites

- Counting items in a list that meet a condition.
- Comparing a few candidate answers and keeping the smallest.
