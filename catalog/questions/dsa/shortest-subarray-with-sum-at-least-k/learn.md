## Pattern

Keep a short queue of candidate starts, and drop each start as soon as it can no longer give a better answer.

## Key insight

Running totals turn "the total of a run" into a difference of two totals. For each end you want the latest start whose total is far enough below. A start that is not smaller than a later start is never needed again, because the later start is closer and no larger.

## Questions that lead there

1. If every number were positive, how would a window grow and shrink? Where does that break with negatives?
2. What do the running totals look like, and how does a run's total come from them?
3. For one end, which start do you want, and why is the latest one usually best?
4. When can a start be dropped for good?
5. How do the queue's front and back change as the ends move along?

## Traps

- **Shrinking a window with negatives.** Ask whether dropping a value from the left can ever raise the total. Let them run `trap-window-shrinks`.
- **Using only the smallest earlier total.** Ask whether the closest start can be the better one. Let them run `trap-old-prefix`.
- **Overflow in the totals.** A run of 100,000 large values passes 32-bit limits. Let them run `large-all-max`.

## Prerequisites

- Running totals and turning a sum into a difference of two of them.
- A double-ended queue, with pops from both ends.
