## Pattern

Finding the gaps in a numbered sequence that each group should have, such as the missing steps of each job.

## Key insight

A missing step has no row, so no record can point at it. Build each job's full list of steps first, then check each step against the records of that same job only.

## Questions that lead there

1. In the example, job B2 has three steps. Which step numbers should it have, and which of them have a record?
2. For job B2, which step is missing, and what would a join from the records to the steps return for that step?
3. A missing step has no row anywhere. What must you build before you can find it?
4. Job Q8 ran its step 2. Does that record say anything about job P7's step 2?
5. How far up should the steps of one job go, and which column tells you?
6. Once every job has its full list of steps, how do you test each step against the records of that job only?
7. If step 1 of one job has three records, how many rows should its missing step 2 give?

## Traps

- **Matching on the step number alone.** They let a record for one job hide a gap in another job. Ask: Job Q8 ran its step 2. Does that tell you anything about job P7's step 2? Run `same-number-elsewhere`.
- **A fixed top step.** They build step numbers only up to 5 for every job. Ask: What is the largest step your list can give, and how many steps does job L9 have? Run `long-sequence`.
- **Starting from the records.** They look only at recorded steps, so a job with no records vanishes. Ask: Job M3 has no records at all. Where would its step 1 come from in your query? Run `no-executions`.
- **Repeated records.** They report a gap once for each record. Ask: Step 1 of R2 was recorded three times. How many rows should its missing step 2 give? Run `repeated-entries`.

## Prerequisites

- Building a list of numbers in SQL with a common table expression.
- Left joins, and checking for a missing match.
- Filtering rows on a condition that uses two columns at once.
- Sorting by two columns with ORDER BY.
