## Pattern

Find the closest pair: join the table to itself so that each row holds two stakes, measure every row, then keep the smallest.

## Key insight

A pair is two different stakes, and the id is the one column two stakes never share. Asking for the first id to be below the second does two jobs. A stake never meets itself, and each pair is there once. Two stakes on the same east line or north line are still a pair.

## Questions that lead there

1. Look at the four stakes and the lines between them. How many pairs are there, and can you tell by eye which line is shortest? (picture: field)
2. Take the first two stakes. Which two gaps can you read from the table, and how do they give the slanted length? (picture: one-line)
3. Why does it not matter that a gap comes out negative? (picture: one-line)
4. The two stakes sit on two rows. How can one query put both on the same row? (picture: every-match)
5. We join the table to itself with no condition. Which joined rows are not pairs, and what would the smallest distance be with them in? (picture: every-match)
6. The other pairs are there twice. Which one condition on the ids drops the copies and the stakes that meet themselves, and why does it miss no pair? (picture: every-match)
7. Look at the row for stakes 2 and 3. How do its two gaps become one distance? (picture: six-pairs)
8. Take the smallest sum of squares. Is that number a length in metres? What is missing, and when do we round? (picture: smallest)
9. Someone asks for different east values in place of the test on the ids. Which pair do they lose? What about different north values? (picture: shared-line)
10. A field has one stake. How many joined rows are left, and what does the smallest of no rows give? (picture: lone-stake)
11. Now ask only for two different ids. How many rows are measured, and does the answer change? (picture: both-ways)

## Traps

- **A stake meeting itself.** The candidate joins the table to itself with no test on the ids. Ask: "One stake stands alone in a field. Which rows does your join give, and how far apart are they?" Let them run `single-stake`.
- **Losing a shared east line.** The candidate asks for different east values. Ask: "Two stakes stand on the same east line, one metre apart. Are they a pair in your query?" Let them run `closest-shares-east`.
- **Losing a shared north line.** The candidate asks for different north values. Ask: "Two stakes share a north value. Does your join still measure them?" Let them run `closest-shares-north`.
- **Returning a squared length.** The candidate takes the smallest sum of squares and stops. Ask: "One stake is one metre east and two metres north of the other. Is the number you return a length in metres?" Let them run `rounding-needed`.

## Prerequisites

- Joining two tables on a condition.
- Giving a table a short name with `AS`.
- The sides of a triangle with a square corner (Pythagoras' theorem).
- `MIN` over all rows, `SQRT` and `ROUND`.
