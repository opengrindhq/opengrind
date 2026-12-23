## Pattern

Finding the gaps in a numbered list that each group should have, such as the missing steps of each job.

## Key insight

A missing step has no row, so nothing in the records can point at it. Build every step each job should have first, from 1 up to that job's own count. Then keep the steps with no record that has the same job and the same step number.

## Questions that lead there

1. BOX should have three steps. Which of them have a record, and which one is missing? What can be missing from MAP? (picture: tables)
2. Try starting from the records and looking one step past each. How many times is BOX's step 2 reported, and what happens to KITE? (picture: after-record)
3. The records can't show every missing step. What must you write down first, and which column tells you how far to go? (picture: build)
4. The first round gives each job its step 1. What does the next round add, and which jobs stop there? (picture: build)
5. MAP has 0 steps. What goes wrong if the first round gives a step 1 to every job? (picture: no-steps)
6. Suppose every job's list stopped at step 5. Job L9 has twelve steps and never ran step 7. Would you find that gap? (picture: fixed-top)
7. LAMP ran its step 2. Does that tell you anything about BOX's step 2? Which columns must a record share with a step? (picture: number-only)
8. Every step now has its matching records beside it. Which steps do you keep, and does BOX's repeated record add a row? (picture: match)
9. Could one list of numbers serve all the jobs? How would each job take only its own steps? (picture: one-list)

## Traps

- **Starting from the records.** The query looks one step past each record, so a gap is reported once for each record before it, and a job with no records vanishes. Ask: "Step 1 of R2 was recorded three times. How many rows should its missing step 2 give?" Let them run `repeated-entries`, then `no-executions`.
- **A step 1 for a job with no steps.** The first round takes every job, so a job with a count of 0 is reported. Ask: "Which rows does your list hold for a job with no steps?" Let them run `zero-steps`.
- **One fixed last step.** The list stops at the same number for every job. Ask: "What is the largest step your list can hold, and how many steps does job L9 have?" Let them run `long-sequence`.
- **Matching on the step number alone.** A record for one job hides the gap in another. Ask: "Q8 ran its step 2. Does that tell you anything about P7's step 2?" Let them run `same-number-elsewhere`, or `every-kind-of-gap`, where every gap is hidden.

## Prerequisites

- Building a list of numbers with a common table expression that adds to its own rows.
- Keeping the rows of one table that have no match in another.
- Matching rows on two columns at once.
- Sorting by two columns.
