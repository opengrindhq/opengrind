## Pattern

Comparing each group with one number worked out from all the groups, then keeping the groups that beat it.

## Key insight

The best average is one number for the whole table. Find it first, then test every job against that same number. Keep only the jobs strictly above it, so a tie does not count.

## Questions that lead there

1. In the example, what is the average copies of job 1, and what is its largest line?
2. Across all three jobs in the example, which average is the highest? What is that number?
3. Compare the largest line of job 2 with that highest average. Is it above it, or level with it?
4. Should a job whose largest line is level with the best average be in the result?
5. Job 2 has only one line. What is its average, and could that average be the best one?
6. If you test job 1 against its own average instead, is the number you compare with the same for every job?
7. Which single number do you need before you can test any job? How would you get it from the averages?

## Traps

- **Testing each job against its own average.** The test uses the job's own average rather than the best one. Ask: "What number is job 1 being compared with in your query?" Let them run `own-average-trap`.
- **Counting a tie as a yes.** They keep a job whose largest line equals the best average. Ask: "When the largest line equals the best average, does the statement keep that job?" Let them run `equal-to-best-average`.
- **Leaving out one-line jobs when finding the best average.** They average only jobs with several lines. Ask: "Does a job with one line have an average, and can it be the highest?" Let them run `single-line-best`.

## Prerequisites

- Grouping rows and taking a maximum or an average for each group.
- Comparing one value with a single number that comes from a subquery.
- The difference between greater than and greater than or equal.
- Reading a table where a job can have one line or several.
