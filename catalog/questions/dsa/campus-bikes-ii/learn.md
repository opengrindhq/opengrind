## Pattern

Bitmask dynamic programming: one least total for each set of bikes taken.

## Key insight

Assignments that took the same bikes leave the same bikes free, for the same next worker. So only the least total for each set of bikes matters.

## Questions that lead there

1. Show `question`. Which bike would you give W0, and what is the total then?
2. Would taking the nearest free bike always work? Show `nearest-first`, then step through it. What did W0's choice cost W1?
3. How could you be sure of the least total, with no cleverness at all? Show `every-assignment`, then step through it.
4. How many assignments are there for ten workers and ten bikes?
5. Find two totals in the tree that used the same two bikes. If a third worker were waiting, what would be different for it?
6. So which of those two totals is worth keeping?
7. What would you store, then, and for which sets? Show `every-set`, then step through it.
8. How do you know which worker is next, from the bikes taken alone?
9. How can one integer say which bikes are taken?
10. In what order can you go through those integers, so that a total is final before you go on from it?
11. When some bikes are left over, which sets can hold the answer?

## Traps

- **Taking the nearest free bike each time.** Ask: "What does this choice cost the worker after it?" Let them run `greedy-trap`.
- **Letting two workers share a bike.** Ask: "Both workers are nearest to the same bike. Who gets it?" Let them run `shared-bike`.
- **Reading the answer from the full mask.** Ask: "With four bikes and two workers, is every bike ever taken?" Let them run `spare-bikes`.
- **Going on from a set that was never reached.** Ask: "What does -1 mean, and which worker would be next once three bikes are taken?" Let them run `spare-bikes`.

## Prerequisites

- Manhattan distance: the difference in x plus the difference in y.
- Setting, testing and counting the bits of an integer.
- Filling a table from smaller cases to larger ones.
