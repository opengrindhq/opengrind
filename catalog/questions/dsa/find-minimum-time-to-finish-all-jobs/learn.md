## Pattern

Backtracking with pruning: try a worker for each job, undo it, and drop every choice that can't beat the best split so far.

## Key insight

A worker's total never goes down, so a choice that already matches the best answer is finished. Two workers with the same total are interchangeable, so only one of them needs a try.

## Questions that lead there

1. Show `question`. What decides when all the jobs are finished?
2. Who would you give the next job to? Show `least-loaded`, then step through it. Which step was the mistake, and when did it show?
3. How would you be sure to find the best split? How many splits is that for 12 jobs and 6 workers?
4. Show `every-split` one part at a time. What do the two numbers in a box say? Which one matters?
5. Look at the two orange boxes. What is the difference between them? Do we need both?
6. The best split so far has a busiest total of 9, and a worker already has 9. What can the jobs still to come do to that total?
7. Which jobs would you give out first, so that a bad choice shows early?
8. Show `cut-branches`, then step through it. Before each step, ask whether this try can still beat the best.
9. At the second last step, A and B both have 6, made from different jobs. Why is it still safe to skip B?
10. Is there a total no split can get below? Show `floor`, then step through it. Why can the search stop there?

## Traps

- **Giving each job to the least busy worker.** Ask whether two long jobs could belong together. Let them run `greedy-trap`. Sorting the jobs first doesn't help: it still gives 7 there.
- **Returning the floor as the answer.** Ask whether whole jobs can always be shared out that evenly. Let them run `example-1`: the floor is 11, but the answer is 12.
- **Stopping at the first finished split.** The first one found is rarely the best. Let them run `example-3`: the first split gives 90, and the answer is 50.
- **Forgetting to take the job back.** Then later tries start from totals that are too high. Let them run `example-4`, which would come out as 9.
- **Sharing one set of tried totals between all the calls.** A total seen for one job says nothing about the next. Let them run `example-1`, which would come out as 22.

## Prerequisites

- Recursion that undoes a choice before it tries the next one.
- Sets, to ask whether a total was seen before.
- Counting choices: k choices for each of n jobs make k to the power of n splits.
