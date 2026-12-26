## Pattern

Count each bit position on its own. The answer is the fullest column of ones.

## Key insight

An AND keeps a 1 only in a column where every member has a 1. So a group works exactly when all its numbers have a 1 in the same column. The largest group for one column is every number with a 1 there, so we count and never try groups.

## Questions that lead there

1. Show `question`. When does the AND of several numbers have a 1 in some column?
2. How would you find the largest group with no cleverness at all? Show `every-group`, then step through it.
3. How many groups does that make for 30 numbers?
4. Look at the groups that worked. What do their rows have in common?
5. Take a group that works. Show `one-column` with its first group, 10 and 14. Which other numbers could join without losing that 1?
6. So how large is the largest group for that one column? Now show everyone in the column.
7. Which column should you choose? Show `count-columns`, then step through it.
8. Could some group be larger than every column's count? Why not?
9. How many columns do you need for values up to 10^7?

## Traps

- **Keeping whatever fits, in order.** Ask: "What did keeping the 6 cost you?" Let them run `greedy-trap`, then show the walk going wrong (keep-if-it-fits).
- **Reading too few columns.** Ask how many binary digits ten million has. Let them run `high-bit-trap`.
- **Dropping repeated values.** Ask whether two equal numbers can be in one group. Let them run `same-six`.
- **One count for all the columns.** Ask when count must go back to 0. Let them run `two-powers`.

## Prerequisites

- Binary digits, and reading one of them with a shift and `& 1`.
- What the AND of two numbers gives.
