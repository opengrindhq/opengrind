## Pattern

A fixed-size sliding window: a run of `minutes` minutes that moves along the day, with a running total updated at its two ends.

## Key insight

Visitors of calm minutes are happy whichever run is picked, so they are added once. A run saves only the visitors of its grumpy minutes. When it moves, one minute joins and one leaves, so what it saves is updated in constant work.

## Questions that lead there

1. Show `question`. If the owner never uses the technique, which visitors are happy?
2. How many places can the calm run go in this day?
3. How would you find the best run with no cleverness at all? Show `every-run`, then step through it.
4. Look down the green columns. What do you notice about them from row to row?
5. So what can be added up once, before picking any run?
6. For one run, which of its visitors does the technique make happy? What does a calm minute inside the run add?
7. Compare the run from minute 0 with the run from minute 1. Which minute is only in the first? Which is only in the second?
8. You know what the first run saves. How do you get what the next one saves?
9. Show `slide`, then step through it. At each step, ask for the new saving before moving on.
10. What does it cost when a calm minute leaves the run?

## Traps

- **The busiest run.** Ask whether a crowded run always saves the most people. Step through the picture of the busiest run, then let them run `total-visitors-trap`.
- **Counting twice.** Ask which visitors inside the run were already added as calm. Let them run `double-count-trap`.
- **A run one minute short.** Ask how many minutes the technique lasts, and how many their run covers. Let them run `run-one-short-trap`.
- **Nothing leaves.** Ask what happens to the saving when the run moves off a grumpy minute. Let them run `all-grumpy-rising`.
- **Taking off a calm minute.** Ask what was added when that minute joined. Let them run `best-inside`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running total in a loop.
