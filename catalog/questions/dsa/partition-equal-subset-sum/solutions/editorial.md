## Try every split

Each number either goes in the first group or not. Trying every choice finds a split if one exists. With 200 numbers there are 2^200 choices, so this is O(2^n) time and O(n) space for the recursion. It is correct, but far too slow.

## Table of reachable sums

First, add up all the numbers. If the total is odd, no split can be equal, so the answer is false. Otherwise, call half the total the target. One group must reach exactly the target, and the other group then gets the rest.

Keep a flag for every sum from 0 up to the target. At the start only 0 is reachable, since the empty group has sum 0. Now take the numbers one at a time. A number `x` makes a new sum wherever `s - x` was already reachable. Go from the target down to `x`, so the update for `x` never uses a flag that `x` has just set. That keeps each number to one use.

Take `[4, 3, 5, 2, 2]`. The total is 16, so the target is 8.

| Numbers used | Reachable sums up to 8 |
|---|---|
| none | 0 |
| 4 | 0, 4 |
| 4, 3 | 0, 3, 4, 7 |
| 4, 3, 5 | 0, 3, 4, 5, 7, 8 |

The sum 8 is reachable (3 + 5), so the answer is true. The other group is 4 + 2 + 2.

Each of the n numbers updates up to S + 1 flags, where S is the target. That is O(n · S) time and O(S) space. With 200 numbers and totals up to 20,000, that is at most about two million steps.
