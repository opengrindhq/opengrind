## Tally each value

The list should hold each number from 1 to n once. Make a tally with one slot for every number from 1 to n. Go through the list and add one to the slot for each value you meet.

When you're done, one slot holds 2: that is the number that appears twice. One slot holds 0: that is the number that went missing. A second pass over the slots reads both off.

Walkthrough on `nums = [3, 1, 3, 4]`, so n is 4:

| Slot | 1 | 2 | 3 | 4 |
|---|---|---|---|---|
| Count after the first pass | 1 | 0 | 2 | 1 |

Slot 2 holds 0, so 2 is missing. Slot 3 holds 2, so 3 appears twice. The answer is `[3, 2]`.

The work is one pass over the list and one over the slots: O(n) time. The slots take O(n) extra space.

Sorting the list first also works, in O(n log n) time, but the tally is shorter and does less work.
