## Pattern

Comparing each group with one number taken from all the groups: a summary row for each group, a second aggregate over those rows, then a test of every group against it.

## Key insight

The best average is one number for the whole table, and it comes from the jobs' averages, not from the lines. So first make one row for each job, then take the highest average from those rows. Test every job against that same number, and keep only the jobs strictly above it.

## Questions that lead there

1. Seven lines and four jobs: what is job 60's average, and which jobs do we want back? (picture: meet)
2. The table has a row for each line. How do you get one row for each job, and which two numbers do you need on it? (picture: one-row-each)
3. Job 63 has a line of 8 copies. Why is its average so much lower? (picture: one-row-each)
4. If you compare each job with its own average, which jobs pass? Should job 62 be one of them? (picture: bar)
5. Which single number must every job beat, and what would you do to the four averages to get it? (picture: bar)
6. What do you get if you take one average over all seven lines, and is it any job's average? (picture: lower-bars)
7. Job 61 has one line. Does it have an average, and what happens to the number to beat if you leave it out? (picture: lower-bars)
8. The best average is a table with one row. How do you put it beside every job, and how many rows come out? (picture: strict)
9. Job 61's largest line is level with the best average. Which sign keeps it out? (picture: strict)
10. If every line in the table asks for the same number of copies, which jobs come back? (picture: what-comes-back)

## Traps

- **Testing each job against its own average.** Each job gets a number of its own to beat, so a job with uneven lines passes even when another job averages more. Ask: "What number is each job being compared with?" Let them run `own-average-trap`.
- **Taking one average over all the lines.** The lines of every job are mixed together, and the result is below the best average. Ask: "How many averages do you work out before you pick the highest one?" Let them run `four-jobs`.
- **Leaving out jobs with one line.** The highest average may belong to such a job, so the number to beat comes out too low. Ask: "What is the average of a job with one line?" Let them run `single-line-best`.
- **Counting a tie as a yes.** The query keeps a job whose largest line equals the best average. Ask: "Is that job strictly above the best average?" Let them run `equal-to-best-average`.
- **Rounding the best average.** Rounded up, it can reach the largest line of a job that should pass. Ask: "Is 5 above 4.5, and is it above 4.5 rounded?" Let them run `fraction-best`.

## Prerequisites

- Grouping rows, and taking a maximum and an average for each group.
- Reading a query's result as a table for the next query, with `WITH` or a subquery.
- What a join does when one of the tables has a single row.
- The difference between greater than and greater than or equal.
