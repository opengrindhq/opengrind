## Pattern

A monotonic deque over prefix sums: keep a queue of starts with rising running totals, and drop each start once it can't give a better answer.

## Key insight

A run's total is one running total minus an earlier one. An earlier start whose total is not smaller than a later start's can never win again: the later one is closer, and its runs add up to at least as much.

## Questions that lead there

1. Show `question`. Which runs reach k, and which of them is the shortest?
2. How would you find it with no cleverness at all? Show `every-start`, then step through it. Why can't a start give up when its total falls?
3. If no number were negative, how would a window grow and shrink? Show `window`, then step through it. What did it miss, and why?
4. How can you get any run's total from two numbers? Show `running-totals`, then step through it.
5. For one end, how small must the total before the run be? If several starts fit, which one do you want?
6. A new total arrives, and an older one is the same or bigger. Can the older start ever win again?
7. A start's run has just reached k. Is that start worth keeping for a later end?
8. After those drops, what order are the waiting totals in? Where do you look first? Show `queue`, then step through it.
9. At the last end, why look at the front again after one run has reached k?

## Traps

- **Shrinking a window with negatives.** Ask: "Can dropping a number from the left raise the total?" Let them run `trap-window-shrinks`.
- **Using only the smallest earlier total.** Ask whether a closer start with a bigger total can still reach k. Let them run `trap-old-prefix`.
- **Checking the front once per end.** Ask what the new front could give. Let them run `example-4`: one look returns 3, and the answer is 2.
- **Leaving out the total 0 before the first number.** Ask how a run that starts at the first number is found. Let them run `example-1`.
- **Overflow in the totals.** A run of 100,000 large values passes 32-bit limits. Let them run `large-all-max`.

## Prerequisites

- Running totals, and a run's total as the difference of two of them.
- A double-ended queue, with pops from both ends.
