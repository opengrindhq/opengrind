## Pattern

Pairing rows of a table with other rows of the same table, where the partner has two values swapped. The running example is a plot with seven stakes: two on (1,2), one on its mirror (2,1), two on (3,3), one on (4,4), and one on (2,4), whose mirror is empty.

## Key insight

A spot with x equal to y is its own mirror, so finding a mirror proves nothing there: the number of stakes decides. Joining raw stakes multiplies rows, and removing the repeats afterwards throws that number away. Count the stakes on each spot first. Then each spot is one row, it carries its count, and the join can only match it once.

## Questions that lead there

1. Look at the stakes and the plot (picture: stakes). Which spots hold more than one stake?
2. Swap x and y for each spot (picture: across). Where does (2,4) land? Where does (3,3) land, and what should it need to count as a pair?
3. Suppose we match every stake with every stake on its mirror (picture: raw-match). How many rows come from (3,3)? After removing repeats, how do (3,3) and (4,4) differ?
4. What could we do before matching, so that each spot is one row and still knows its number of stakes (picture: count-spots)?
5. Now each spot looks for its mirror among the counted spots (picture: match-spots). Which columns must be equal, and which spot finds nobody?
6. Four rows are left (picture: keep-rows). Which two should go, and what test removes each?

## Traps

- **Matching raw stakes.** Repeated stakes multiply the matches. Ask: "How many rows does one pair give when one spot holds two stakes and its mirror holds three?" Let them run `duplicate-stakes`.
- **Listing a lone diagonal stake.** They remove repeats and keep every match with x at most y, without asking for a second stake. Ask: "One stake stands on (2,2). What is it paired with?" Let them run `lone-diagonal-only`.
- **Listing a pair in both orders.** They keep every match. Ask: "Does the pair (1,9) and (9,1) appear once or twice in your result?" Let them run `one-way-only`.

## Prerequisites

- Joining two tables on a condition with two parts.
- Counting rows in groups with `GROUP BY` and `COUNT`.
- Filtering rows by comparing two columns.
- Naming a query with `WITH` so it can be used twice.
