## Pattern

Comparing two rows of one table that a row of another table names. The running example has three stations: Hazel and Maple hold the same number of bikes, and Aspen owes some. Five checks name them: Aspen < Hazel, Aspen < Aspen, Hazel > Aspen, Hazel > Maple, and Hazel = Maple.

## Key insight

A check holds two names, and each name's count is in its own row of `stations`. So the table is read twice, once for the left name and once for the right. Both counts then stand on the check's row. The text in `op` picks which one of three tests to use. Equal counts fail `>` and `<`, and pass `=`.

## Questions that lead there

1. Look at the two tables (picture: meet). Judge Aspen < Hazel by hand. Which rows of `stations` did you read?
2. Look up only the left name of each check (picture: left-count). What does each check have now, and what is still missing?
3. Suppose one station row had to match both names (picture: one-row-two-names). Which checks come back, and why only those?
4. Where can the right count come from, if one row can't give both (picture: right-count)? Can this drop or repeat a check?
5. Both counts are on the row. Work out all three tests for Hazel > Maple (picture: choose-test). Which result does the check ask for?
6. How do you turn the text in `op` into that choice (picture: choose-test)? What text goes in `holds`?
7. Hazel and Maple are equal. What changes if the greater-than test lets equal counts through (picture: slips)?
8. In Aspen < Hazel, which count goes on the left of the test (picture: slips)? What happens if you swap them?
9. Could one condition do the work of the three branches (picture: one-condition)? Why can at most one of its parts be true?

## Traps

- **One row for both names.** They look up one station and ask it to match both names. Ask: "Can one station be called both Aspen and Hazel?" Let them run `every-case-at-once`.
- **Ties passing a strict test.** They treat greater-than as at least. Ask: "Two stations hold the same number of bikes. Does one have more?" Let them run `ties-and-zero`.
- **Sides swapped on less-than.** They compare the right count with the left one. Ask: "On a less-than check, which station should have the smaller count?" Let them run `mixed-operators`.

## Prerequisites

- Joining one table to another on a matching column.
- Giving a table a short name, an alias, in a query.
- Comparing numbers with `>`, `<` and `=`, including negative ones.
- Returning a different value for each row, depending on a condition.
