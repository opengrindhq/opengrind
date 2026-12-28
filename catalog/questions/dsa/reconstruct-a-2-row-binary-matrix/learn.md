## Pattern

Greedy choice, with the forced columns first. Settle what has only one possibility, then share out what is left.

## Key insight

A column with a 2 needs a 1 in both rows, so it has no choice. The columns with a 1 are all alike, so only how many go to each row matters, not which ones. Give the columns with a 2 their room first, and the rest can go to any row that still needs a 1.

## Questions that lead there

1. Show `question`. What can the two cells of a column be if the column adds up to 0? To 1? To 2?
2. Which of those columns leave you a choice?
3. Try the simplest plan: go left to right, and give each 1 to the top row while it needs one. Show `left-to-right`, then step through it.
4. The last column got stuck. Which earlier column took the 1 it needed, and where could that column have gone instead?
5. So which columns should get their 1s before any others? Show `settle-then-place`, and step through the first pass.
6. What would it mean if a row's need dropped below 0 during that pass?
7. Now only the columns with a 1 are left. Does it matter which of them the top row takes?
8. Step through the second pass. How do you know at the end that the matrix is right?
9. What if a row still needs a 1 when the columns run out? Show `none-fits`, then step through it.
10. The grand totals agree, and still no matrix fits. How can that happen?

## Traps

- **Filling left to right.** Ask: "How many 1s can the top row still give when the last column comes?" Let them run `full-column-last`.
- **Returning without the last check.** Ask what each row of their matrix adds up to. Let them run `sum-mismatch-trap`.
- **Comparing only the grand totals.** Ask how many 1s the bottom row must hold for the two columns with a 2. Let them run `twos-exceed-lower`.

## Prerequisites

- Lists, and going through one from start to end.
- Keeping a running count of what is still needed.
- Saying why a greedy step is safe, at least informally.
