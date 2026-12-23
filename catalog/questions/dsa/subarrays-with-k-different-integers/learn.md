## Pattern

A sliding window that counts, run twice. "Exactly k" is hard to count directly, so count "at most k" and take away "at most k - 1".

## Key insight

Cutting numbers off the front of a subarray never adds a different value. So for a fixed end, every start inside the window fits, and the window's width counts them all at once.

## Questions that lead there

1. Put up `question`. Does 2, 2, 3 count here? How many different values does it have?
2. How would you check every subarray? Put up `every-start` and step through it. What does one row of the grid hold?
3. At the red cell, why is it safe to stop and skip the longer ones?
4. When does that stop never come? How many subarrays is that for 20,000 equal numbers?
5. A subarray has at most k different values. Cut its first number off. Can it have more than k now?
6. So for one end, if you know the earliest start that fits, how many starts fit?
7. Put up `two-passes` and step through the first pass. What does each step add to the total, and why?
8. When 4 joins, left moves past more than one number. What tells it when to stop?
9. The blue cells have at most 2 different values. Which of them do we not want, and how could the same code count those?
10. Step through the second pass. What do the blue cells with no cross have in common?
11. Each edge only moves forward. What does that say about the work in one pass?

## Traps

- **Adding one for each end.** Ask: "With 1, 1, 2 and k equal to 2, how many subarrays ending at the 2 count?" Put up the picture one-per-end and let them run `repeat-before-new`.
- **Counting at most k and stopping there.** Ask: "Does a subarray with one value count when k is 2?" Let them run `two-of-three`.
- **Checking every subarray.** Ask: "When all the numbers are equal and k is 1, does the inner loop ever stop early?" Let them run `max-all-same`.
- **Leaving a zero in the counts.** Ask: "After a value's last copy leaves the window, should it still count as one of the different values?" Let them run `example-1`.

## Prerequisites

- Two pointers that only move forward.
- Counting copies of a value with a hash map or an array.
