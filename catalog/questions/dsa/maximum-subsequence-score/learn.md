## Pattern

Sort by one list, and keep the best k values of the other list in a bounded heap while you sweep.

## Key insight

Fix the minimum by the nums2 value: as you walk from the largest nums2 value downwards, every position you have passed is allowed, and the current value is the smallest one that can appear. So the best score with this minimum is the sum of the k largest nums1 values seen so far, times the current nums2 value. A heap of size k keeps those k values, and it drops the smallest one each time a new value makes it too big.

## Questions that lead there

1. If you fix the smallest nums2 value you will accept, which positions can you pick from?
2. Among those positions, which k nums1 values give the biggest sum?
3. Why is the current nums2 value a safe stand-in for the minimum of the chosen positions?
4. If you walk the positions from the largest nums2 value down, what do you know about every position you have passed?
5. When you have more than k values, which one should leave, and why is it always safe?
6. What data structure gives you the smallest value in the set quickly?

## Traps

- **Taking the largest nums1 values.** Ask: "What is the smallest nums2 value among them, and does it limit the score?" Let them run `single-pick`.
- **Scoring before k values are held.** Ask: "How many positions are you choosing when you score?" Let them run `zero-weight`.

## Prerequisites

- Sorting a list of indices by a key.
- Heaps, in particular keeping the k largest values.
- Running totals that go up and down as values enter and leave.
