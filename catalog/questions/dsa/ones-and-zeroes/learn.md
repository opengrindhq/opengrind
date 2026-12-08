## Pattern

Choose items with two limits at once. Keep a table over both budgets, and let each item improve the table from the largest budgets down.

## Key insight

The state of a choice is just the zeros and ones spent so far. For every pair of budgets, store the most strings you can fit. A new string can only help a pair it fits, and then it helps by exactly one over the best count for the pair it leaves behind. Walking the table from the top keeps each string to one use.

## Questions that lead there

1. Each string can be taken or left out. How many groups is that for 600 strings?
2. When you decide about one string, what is the least you need to know about what you have already picked?
3. Can you keep the best count for each pair of budgets, instead of every group?
4. If a string costs some zeros and some ones, what does picking it do to the best count of the budgets it leaves?
5. In which order must you visit the budgets, so that a string doesn't feed its own count?

## Traps

- **Taking the shortest string first.** A short string can block two others that fit together. Let them run `greedy-trap`.
- **Counting the same string twice.** Walking the budgets upward reuses a string. Let them run `single-string-repeat`.
- **Swapping the zero and one counts.** A string charged against the wrong budget gives a wrong count. Let them run `swapped-counts`.
- **Merging the two budgets.** Zeros and ones have separate limits. Let them run `nothing-fits`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- The 0/1 knapsack idea: each item is taken at most once.
