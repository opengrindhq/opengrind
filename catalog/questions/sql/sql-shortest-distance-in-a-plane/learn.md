## Pattern

Finding the closest pair among a set of points, where the table is compared against its own rows.

## Key insight

Every pair of different stakes must be compared once, and the answer is the least distance among those pairs. A stake compared with itself gives distance zero, so the two stakes of each pair must be different rows. Pairs that share an east or north value still count. Take the minimum last, then round once.

## Questions that lead there

1. In the example, how many different pairs of stakes are there, and how many would you have to measure by hand?
2. For stakes 2 and 3, what are the differences in their east and north values, and how would you turn those two differences into one distance?
3. If you measure a stake against itself, what distance do you get? Does that number tell you anything about the shortest real distance?
4. Stakes 1 and 2 in your own small test share an east value. Would you still measure them against each other? Why or why not?
5. Once you have a distance for every pair, how would you pick out the single smallest one?
6. Does it matter whether a pair is measured once or twice, and does either choice change the smallest distance?
7. At what stage should the number be rounded, and why only at that stage?

## Traps

- **Dropping shared lines.** They exclude pairs with the same east value, to avoid measuring a stake against itself. Ask: "Two stakes sit on the same east line, one metre apart. Do they still form a pair?" Run `closest-shares-east`.
- **Dropping shared north lines.** They make the same exclusion on north values. Ask: "If two stakes share a north value and are one metre apart, which pairs are you leaving out?" Run `closest-shares-north`.
- **Returning a squared length.** They return the sum of squared differences and never take the final step. Ask: "What unit is your number in, and is it the length between the two stakes?" Run `rounding-needed`.
- **Inventing a distance.** They return zero, or no row at all, when there is one stake. Ask: "With only one stake on the field, is there any pair to measure?" Run `single-stake`.

## Prerequisites

- Joining a table to itself on a shared condition.
- Arithmetic on differences and squares in SQLite.
- MIN over all rows.
- ROUND to a number of decimal places.
