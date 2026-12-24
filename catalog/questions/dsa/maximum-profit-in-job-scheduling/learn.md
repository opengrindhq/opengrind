## Pattern

Dynamic programming over jobs sorted by end time: take each job or skip it, with a binary search for the jobs that fit before it.

## Key insight

In order of end, the jobs that end by a given start are always the first few. So the best total that fits before a job is one box, already filled in.

## Questions that lead there

1. Show `question`. Which jobs can be taken together here, and what do they earn?
2. Would you take the best paid job first? Show `best-paid`, then step through it.
3. Suppose we know which job we take last. Which jobs can come before it?
4. How would you find the best total that ends with each job? Show `chain`, then step through it.
5. How many earlier jobs does that check for the last of 50,000 jobs?
6. Say we take the job from 6 to 11. Which jobs fit before it? Show `block` up to the order given.
7. What changes when the jobs stand in order of end? Now show the second row.
8. So what one number do we need from those first few jobs?
9. For each job we can take it or skip it. What does each choice earn? Show `take-or-skip`, then step through it.
10. The end times are sorted. How do you find where the green block stops without checking every job?

## Traps

- **Taking the best paid job first.** Ask what one long job does to the short jobs it blocks. Let them run `greedy-profit-trap`.
- **Taking the job that ends first.** Ask whether ending early means earning well. Let them run `earliest-finish-trap`.
- **Treating jobs that touch as a clash.** Ask what the statement says about a job that starts when another ends. Let them run `touching-chain`.
- **Forgetting to sort.** Ask what makes the jobs that fit stand together at the front. Let them run `unsorted-jobs`.
- **Forgetting to skip.** Ask what a box should hold when taking the job earns less than the box before. Let them run `long-job-hides`.

## Prerequisites

- Sorting records by one field.
- Binary search on a sorted list, including what it returns when the value appears or is missing.
- Filling a list of best answers, each from earlier ones.
