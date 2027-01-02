## Pattern

A greedy order, where each slot takes the value that helps right now, then a formula that replaces building it.

## Key insight

The first i values can't have a MEX above i, or above k, the MEX of the whole array. Placing 0, 1, 2 and so on first reaches the lower of those two limits in every slot.

## Questions that lead there

1. Show `question`. What is the MEX of 2 and 0? What is it once a 1 joins them?
2. How would you find the best order with no cleverness at all? Show `every-order`, then step through it.
3. What do you notice about the start of the winning row?
4. How many orders would ten values have?
5. Would sorting the array do? Show `sorted-stall`, then step through it. What did the second 0 do for the sum?
6. Where should the spare copies go instead?
7. With i values placed, how high can the MEX be, in any order? And how high can it ever get for this array?
8. Show `staircase`, then step through it. Why can no order fill a crossed cell?
9. Which single fact about the array decides the shape of the staircase? Show `find-gap`, then step through it.
10. Can you count the filled cells without building the order? Show `two-parts`, then step through it.

## Traps

- **Adding up over the sorted array.** Ask what a second 0 does for the MEX. Let them run `sorted-trap`.
- **Counting different values instead of finding the gap.** Ask whether a 7 helps when 2 is missing. Let them run `three-values`.
- **Starting to count from the smallest value in the array.** If there is no 0, every prefix has MEX 0. Let them run `no-zero-unsorted`.
- **A 32-bit sum.** The sum passes 5 billion for the largest arrays. Let them run `permutation-max` in C++ or Java.

## Prerequisites

- A hash set, and why a lookup in it takes constant time on average.
- The sum 1 + 2 + ... + k.
