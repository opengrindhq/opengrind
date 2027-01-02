## Pattern

Greedy choice, with the forced columns first. Settle what has only one possibility, then share out what is left by count.

## Key insight

A column with two houses fills both rows, so it has no choice. The columns with one house are all alike, so only how many of them go to the top row matters, not which ones.

## Questions that lead there

1. Show `question`. What can the two cells of a column be if its count is 0? If it is 1? If it is 2?
2. Which of those columns leave you a choice?
3. Try the simplest rule: go left to right, and put a single house on top while the top row needs one. Show `top-too-soon`, then step through it.
4. The last column went wrong. Which earlier column took its place on top, and where else could that house have gone?
5. Before you put a single house on top, what would you want to know about the later columns? Show `look-ahead`, then step through it.
6. How many times was column 5 read? What would that cost with 100,000 columns?
7. Which columns were we looking ahead for, and did they ever have a choice? So which should be filled before the others? Show `forced-first`, then step through it.
8. At the end of that pass, what do the two needs have to add up to?
9. Now only the columns with one house are left. Does it matter which of them go on top? Show `split-singles`, then step through it.
10. Take counts 2, 0, 1 with 0 houses on top and 3 below. The totals agree. Why does no grid fit?

## Traps

- **Giving the top row every single house it can take.** Ask: "What does the next column need from the top row?" Let them run `top-first-trap`.
- **Leaving out the check that no need is below zero.** Ask how many houses column 0 puts in the top row, and how many are allowed. Let them run `row-short`.
- **Leaving out the check on the number of waiting columns.** Ask them to add up the bottom row of the grid they return. Let them run `example-2`.

## Prerequisites

- Lists, and going through one from start to end.
- Keeping a running count of what is still needed.
- Saying why a greedy step is safe, at least informally.
