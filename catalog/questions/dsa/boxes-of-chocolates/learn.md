## Pattern

A running total from the first box, and a map from each leftover to the first running total that left it.

## Key insight

A run holds the running total at its end minus the running total just before it. That is divisible by `k` exactly when both totals leave the same leftover. Running totals never fall, so the first total with that leftover is the smallest, and taking it away leaves the most.

## Questions that lead there

1. Show `question`. Can you find a run that splits evenly among the 5 children? Is there one that holds more?
2. How would you find the best with no cleverness? Show `every-run`, then step through it.
3. How many runs is that for 100,000 boxes?
4. Keep one total from the first box of 10, 2, 5, 15. What is it after each box?
5. The total at the end is 32, and before the 5 it was 12. What do the boxes 5 and 15 hold?
6. What do 32 and 12 each leave over after dividing by 5? What happens to those when you subtract?
7. So what must be true of the totals before and at the end of a run that divides evenly?
8. The total 17 leaves 2 over as well. Which should you take away from 32, 12 or 17?
9. How could you know that total without looking back? Show `first-totals`, then step through it.
10. Why does the table start with leftover 0 and total 0?

## Traps

- **Keeping the latest total.** Ask which earlier total leaves more when you take it away. Let them run `last-seen-trap`.
- **Leaving out the starting total of 0.** Ask: "What was the total before the first box?" Let them run `example-2`.
- **Returning 0 when nothing divides evenly.** Let them run `example-3`.
- **Treating a best total of 0 as no answer.** Ask how much each child gets from an empty box. Let them run `single-box-zero`.
- **Returning the total, not the share.** Let them run `example-1`.

## Prerequisites

- Arrays and a single pass over them.
- Division with a remainder.
- A hash map from a key to a value.
