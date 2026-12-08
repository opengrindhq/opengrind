You are given `N` jobs. Job `i` is the list `jobs[i]` of three values: its id, its deadline, and its profit. Every job takes exactly one time slot, and only one job can run in a slot. Slots are numbered from 1.

A job earns its profit only if it finishes by its deadline, which means it runs in a slot no later than the deadline. Jobs that miss their deadline earn nothing.

Choose which jobs to run, and in which slots, to get the most profit.

Return a list of two values: the number of jobs you run, and the maximum total profit. The id of a job plays no part in the answer.

## Constraints

- `1 <= N <= 10^4`
- Each `jobs[i]` holds three whole numbers: id, deadline, profit
- `1 <= deadline <= N`
- `1 <= profit <= 500`
