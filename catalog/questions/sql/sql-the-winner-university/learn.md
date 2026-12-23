## Pattern

Two groups compared by a count, where a repeated member counts once and an empty group must still give a zero: one distinct count for each group, both on one row, then a CASE.

## Key insight

A row is an exam, but the contest is between students. So each university needs one number: how many different students reached the cut-off. A count with no grouping always gives one row, so that number is there even when nobody qualifies, and the two can always be compared.

## Questions that lead there

1. Look at the rows of both tables. How many exams does each university have, and how many students? (picture: meet)
2. Student 1 is in both tables. Is that one person or two? (picture: meet)
3. Which exams should stay? Look closely at the student who scored exactly 90. (picture: cut-off)
4. Suppose the filter keeps only scores above 90. How many students does each side have then, and what would the answer be? (picture: cut-off)
5. Count the rows that are left for each university. Who wins, and is that fair? (picture: exams-or-students)
6. What should you count so that Marlow's student with several passing exams adds just one? (picture: exams-or-students)
7. Here is a contest where nobody at Marlow reaches 90. If one query groups the passing rows by university, what does it return for Marlow? (picture: always-a-number)
8. What does a count over no rows give when there is no grouping? How does that help? (picture: always-a-number)
9. You have two results of one row each. How do you get both numbers onto one row, and how do you turn them into a name? (picture: compare)
10. Both counts are 0. What does your first test say, and where should a tie end up? (picture: level-counts)

## Traps

- **A strict cut-off.** The filter asks for more than 90 and drops a student who scored exactly 90. Ask: "What does your filter do with a score of exactly 90?" Let them run `exact-threshold`.
- **Counting exams.** The query counts the rows that pass, so one student with three passing exams counts three times. Ask: "How much should one student add to the count?" Let them run `repeated-student`.
- **A side that vanishes.** The query groups the passing rows by university and joins the two counts. A university where nobody passes has no row, so the join returns nothing. Ask: "How many rows are there for Marlow after grouping?" Let them run `one-side-empty`.
- **A tie as a win.** The first test lets Ferncliff win whenever it is not behind. Ask: "What should the answer be when both counts are zero?" Let them run `tie-both-zero`.

## Prerequisites

- Filtering rows with WHERE and comparison operators.
- Counting rows, and counting the different values in a column.
- What a count gives over no rows, with and without grouping.
- Choosing a value with CASE.
