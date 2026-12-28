## Pattern

Scan once from left to right, and keep on a stack only the values that a later number can still pair with, each with its count of copies.

## Key insight

A bigger number blocks every smaller one before it, for good. So for each right end, the starts that count are the element itself and the copies of its value still on the stack. One count adds them all at once.

## Questions that lead there

1. Show `question`. Why does one of these count and the other not?
2. How would you count with no cleverness at all? Show `every-subarray`, then step through it.
3. How many subarrays do 100,000 numbers have?
4. Fix the right end instead. What value must the start hold, and what may lie between the two?
5. A 2 is followed by a 4. Can that 2 ever be the start of a longer subarray that counts?
6. So which earlier numbers can you forget when a bigger one arrives?
7. Look at the values you keep. Which is the smallest, the oldest or the newest? Why?
8. Several equal values are still in view. Do you need them one by one, or is a count enough?
9. What does a new number do to the values you keep? Show `copies-in-view`, then step through it.
10. The last 3 has another 3 before it. Why does it add only one?
11. How many subarrays does one step settle? Show `settled-columns`, then step through it.
12. How many times can one number go on the stack, and come off?

## Traps

- **Pairing only with the nearest equal value.** Ask how many pairs three equal numbers make. Let them run `equal-run-three`.
- **Taking equal values off with the smaller ones.** Ask what happens to the earlier copies. Let them run `all-four-equal`.
- **Counting equal values and ignoring what lies between.** Ask whether a 9 between two 3s matters. Let them run `bigger-blocks`.
- **Forgetting the element alone.** Ask for the answer when there is one number. Let them run `one-element`.
- **Keeping the total in 32 bits.** Ask how many subarrays count when all 100,000 numbers are equal. Let them run `max-all-equal`.

## Prerequisites

- Using a stack: push, pop and look at the top.
- Knowing what a subarray is, and how many an array has.
- Keeping the largest value seen so far in a pass.
