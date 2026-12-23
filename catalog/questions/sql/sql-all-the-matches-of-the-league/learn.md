## Pattern

Pairing every row of a table with every other row of the same table, in both orders: a self-join with a test that the two ids differ.

## Key insight

A fixture holds two crews, so the query reads the crew table twice, once for the home crew and once for the away crew. With no condition, every crew also meets itself. Two rows are the same crew only when their ids match, so asking for different ids cuts those rows and nothing else. Both orders of every pair stay, even when two crews share a name.

## Questions that lead there

1. Look at crews 2 and 3. How many fixtures do they play, and what is different between them? (picture: league)
2. Each row of the table holds one crew. How can one query put a home crew and an away crew on the same row? (picture: every-pair)
3. If every home row meets every away row, how many rows do three crews give? (picture: every-pair)
4. Which of those rows are not fixtures, and what do their two ids have in common? (picture: id-test)
5. Tide against Tide comes back twice. Is one of the rows a mistake? (picture: id-test)
6. Someone tests for different names. Which fixtures do they lose? (picture: name-test)
7. Someone asks for the home id to be lower than the away id. Who is never at home? (picture: one-way)
8. In the league of Ash, Mo and Zed, who should be at home in the first row, and what do we sort by? (picture: row-order)
9. A league has one crew. What does the join give with no condition, and what with the id test? (picture: lone-crew)
10. Now start from every row with every row, and test the ids afterwards. Does the answer change? (picture: filter-after)

## Traps

- **Comparing names.** The candidate takes two crews for one when their names match. Ask: "Two crews are both called Tide. Do they play each other in your query?" Let them run `duplicate-names`.
- **Keeping each pair once.** The candidate asks for the first id to be lower than the second, so half the fixtures go. Ask: "With only Pike and Rook, is Rook ever at home?" Let them run `two-crews`.
- **A crew against itself.** The candidate joins the table to itself with no test. Ask: "Only one crew is on the list. How many fixtures should come back?" Let them run `one-crew`.
- **Sorting by name.** The candidate sorts by the two columns of the output. Ask: "Which crew has the lowest id here, and is it at home in your first row?" Let them run `id-order`.

## Prerequisites

- Joining two tables on a condition.
- Giving a table a short name, so that it can be read twice.
- The signs `<>` (not equal) and `<` (less than).
- Sorting by more than one column.
