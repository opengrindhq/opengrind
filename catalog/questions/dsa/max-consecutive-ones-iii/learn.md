## Pattern

Sliding window: keep the longest stretch that still fits as its right end moves along the list.

## Key insight

Choosing zeros to turn is the same as finding the longest stretch with at most `k` zeros. When a new zero makes one too many, every start up to the oldest zero in the window is finished. The left end moves just past that zero and never comes back.

## Questions that lead there

1. Show `question`. Pick any stretch. What tells you whether you can make it all ones?
2. So what are we looking for, without choosing any zeros at all?
3. How would you find it with no cleverness? Show `every-start`, then step through it.
4. The walk from 0 stops at the second zero. Why is there no need to look at longer stretches from 0?
5. Which boxes do the later walks count again?
6. Now a window has one zero too many. Which end can fix it, and how far must it move? Show `window`, then step through it.
7. Could the left end ever need to go back?
8. When the window fits again, why is it the longest stretch that ends here?
9. What is the window when `k` is 0 and the new element is a zero? Show `no-turns`.
10. There is a loop inside a loop. How many moves does each end make in total?

## Traps

- **Starting again after the zero that broke the window.** Ask: "Could the best stretch begin before that zero?" Let them run `restart-trap`.
- **Turning the first zeros.** Ask: "Is the first zero always the best one to turn?" Let them run `first-zeros-trap`.
- **Changing the count for a one.** Ask: "The left end just passed a one. What happens to the zero count?" The last step of the window picture passes two ones before a zero.

## Prerequisites

- Walking a list with two indices.
- Counting matching items while moving through a list.
