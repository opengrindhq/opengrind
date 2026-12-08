## Pattern

A window that slides across an array and keeps a small count of what it holds. Counting a property that is hard to count directly is often easier as a difference of two easier counts.

## Key insight

For a fixed right end, the valid left ends form one unbroken block. So the number of subarrays ending there is the width of the window, and the window can give that width in one step without checking each start.

## Questions that lead there

1. Pick a right end. Which left ends give a subarray with at most k values?
2. Why is it easier to count "at most k" than "exactly k"?
3. If you subtract the count of "at most k minus one" from the count of "at most k", what is left?
4. How do you keep the number of different values in the window up to date as its ends move?

## Traps

- **Counting one window per right end.** Ask: "With one, one, two and k equal to two, how many subarrays end at the two?" Let them run `repeat-before-new`.
- **Counting at most k without subtracting.** Ask: "Does a subarray with one value count when k is two?" Let them run `two-of-three`.
- **Checking every subarray.** Ask: "For the all-same array of twenty thousand values, how many subarrays are there, and how many does each start check?" Let them run `max-all-same`.

## Prerequisites

- Two pointers that move in one direction.
- Counting occurrences with a map or an array.
