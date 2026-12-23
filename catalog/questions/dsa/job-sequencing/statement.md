You are given `N` jobs. Job `i` is the list `jobs[i]` of three integers: its id, its deadline and its profit.

Time is split into slots, numbered from 1. Each job fills exactly one slot, and only one job can run in a slot. A job earns its profit only if it runs in a slot no later than its deadline.

Choose which jobs to run, and in which slots, to earn the most profit in total.

<figure data-figure="question"></figure>

Return a list of two integers: the number of jobs that run, and the total profit they earn. Every choice that earns the most runs the same number of jobs, so the answer is never a tie.

An id is only a label. Ids may repeat, and they don't affect the answer.

## Constraints

- `1 <= N <= 10^4`
- `1 <= deadline <= N`
- `1 <= profit <= 500`
