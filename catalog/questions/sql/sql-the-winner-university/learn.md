## Pattern

Two groups compared by a count, where a repeated student must count once and an empty group must still give a zero.

## Key insight

Each university needs one number: how many different students reached the cut-off. Count students, not rows, and make sure an empty table still gives a zero before the two numbers are compared.

## Questions that lead there

1. Find a student in the Ferncliff table who has more than one row. How many students is that, and how many rows do they have?
2. Suppose Ferncliff student 1 had a second row of 95 instead of 60. How many rows at or above the cut-off would that student have, and how many students is that?
3. What should happen to a student whose score is exactly 90? Check that row against your filter.
4. Suppose Marlow's table has rows but none of them reaches 90. What number should Marlow get, and what does a query that groups the rows by university return for Marlow?
5. How could you get one number per university that is always present, even when it is zero?
6. Once you have both numbers, what should the answer be when they are equal?

## Traps

- **Strict cut-off.** They write greater than 90 and drop a student who scored exactly 90. Ask: what does your filter do with a score of exactly 90? Run `exact-threshold`.
- **Counting rows.** They count qualifying rows, so one student with three passing exams counts three times. Ask: how many students does a Marlow student with three qualifying exams add to the count? Run `repeated-student`.
- **Vanishing empty side.** They group the rows, and a university with nothing qualifying has no line at all, so the comparison returns nothing. Ask: what is left in the result when Marlow has no line? Run `one-side-empty`.
- **Tie as a win.** They return Ferncliff whenever it is not behind. Ask: what should the answer be when both counts are zero? Run `tie-both-zero`.

## Prerequisites

- Filtering rows with WHERE and comparison operators.
- How COUNT works, and how it treats repeated values.
- Using CASE to choose a value from a comparison.
- Combining two counts into one row.
