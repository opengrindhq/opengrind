## Pattern

Greedy after sorting: take the largest item left until the total is reached.

## Key insight

Packs can be split, so only the total number of apples matters. No group of `k` boxes holds more than the `k` largest, so one try for each group size is enough.

## Questions that lead there

1. Show `question`. A pack can be split. So what do we need to know about the packs?
2. When is a group of boxes good enough?
3. With no cleverness at all, how would you find the smallest group that works? Show `every-group`, then step through it.
4. Why does it try all the pairs before any group of three?
5. Look at the finished grid. What is the best number in the row of pairs, and which two boxes make it?
6. Could any other pair hold more than those two? What happens if you swap one box for a larger one?
7. So how many groups of each size do you need to try? Show `fill`, then step through it.
8. At the last box taken, how do we know that one box fewer could not work?
9. What does the code do when the room equals the number of apples exactly?

## Traps

- **Taking the smallest boxes first.** Ask: "Which box would you grab for 10 apples?" Let them run `small-boxes-first`.
- **Taking the boxes in the order given.** Ask whether the order of the list means anything. Let them run `mixed-sizes`.
- **Stopping only when there is room to spare.** Ask what happens when the boxes hold exactly enough. Let them run `fifty-run`.
- **Giving each pack its own box.** Ask whether two packs can share a box. Let them run `example-1`.

## Prerequisites

- Adding up a list.
- Sorting a list from largest to smallest.
