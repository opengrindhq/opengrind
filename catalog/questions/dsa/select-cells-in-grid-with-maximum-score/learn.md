## Pattern

Bitmask dynamic programming: take the values one at a time, and keep one best sum for each group of rows already used.

## Key insight

Once a value has been offered, it never comes back. Only the rows already used affect what comes next, so for each group of rows the best sum is enough. Ten rows make just 1,024 groups.

## Questions that lead there

1. Show `question`. What goes wrong if each row takes its largest value?
2. How would you find the best sum with no cleverness at all? Show `every-choice`, then step through it.
3. How many choices could a grid of ten rows and ten columns have?
4. Look at the two orange boxes. What is the same below them, and which one can you forget?
5. Going row by row, what must you remember about the earlier rows? How many different values could that be?
6. Which are there fewer of, rows or values? So which would you rather remember?
7. Suppose the values go one at a time, and each picks a row or nobody. What do you need to know from the earlier values? Show `same-future`.
8. A value comes up. Which boxes can it start from, and which boxes does it change? Show `one-value-at-a-time`, then step through it.
9. The 9 is in both rows. How do we make sure it is used only once?
10. What goes wrong if we don't copy the boxes first? Show `no-copy`, then step through it.
11. How can one integer say which rows are used?
12. Which box holds the answer?

## Traps

- **Taking the largest value in each row.** Ask: "Both rows want the 9. What does each have to fall back on?" Let them run `greedy-trap`.
- **Adding a value to a sum that already has it.** Ask: "You changed that box a moment ago. Which value is in it?" Let them run `limit-values`.
- **Returning only the box for all the rows.** Ask: "Can every row always be used?" Let them run `column-of-repeats`, where two rows hold nothing but a 7.
- **Adding up the largest different values.** Ask whether two of them could be in the same row. Let them run `falling-rows`.

## Prerequisites

- Trying every choice with recursion, and undoing a choice.
- Setting and testing one bit of an integer.
- Filling a table of best sums from earlier ones.
