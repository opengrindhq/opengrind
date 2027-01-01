## Pattern

Binary search on the answer, where each check matches tasks to workers greedily with a deque.

## Key insight

If k tasks can be finished, so can k - 1, so we can search for the largest count. To check a count, a worker who can do the easiest task left takes it with no pill. Otherwise they spend a pill on the hardest task it lets them reach.

## Questions that lead there

1. Show `question`. What makes this harder than matching tasks to workers without pills?
2. Suppose someone has already given out the pills. How would you match the tasks then?
3. So how could you solve it with no cleverness? Show `every-pill-choice`, then step through it.
4. How many ways are there to give out the pills when there are many workers?
5. Ask a smaller question: can exactly 3 tasks be finished? Which 3 tasks would you try, and which 3 workers?
6. The weakest of those workers can do the easiest task alone. Should they? What if a later worker had it instead?
7. Another worker can't do the easiest task alone. They take a pill. Which task should they do with it?
8. Show `one-count`, then step through it. Why does the check of 5 tasks fail?
9. If 3 tasks can be finished, what do you know about 2? If 5 can't, what do you know about 6?
10. Show `halve-counts`, then step through it. Why does low move onto mid, but high move below it?

## Traps

- **Spending the pill on the easiest task.** Ask: "Could the next worker have done that one alone?" Let them run `easiest-pill-trap`.
- **Giving a pill to a worker who could do the easiest task alone.** Ask what that pill could have done later. Let them run `early-pill-trap`.
- **Checking a count with the weakest workers.** Ask who they would pick for 4 tasks. Let them run `example-4`.
- **Giving out more pills than there are.** Ask how many are left after each worker. Let them run `pills-on-weak-workers`.

## Prerequisites

- Sorting, and binary search on a sorted list.
- A deque: adding at the back, and taking from either end.
- Saying why a greedy step is safe by swapping two choices.
