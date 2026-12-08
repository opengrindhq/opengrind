## Pattern

Prefix and suffix decomposition via total sum subtraction.

## Key insight

The total sum of an array is constant. At any index `i`, the sum of all elements to the right equals the total sum minus the running prefix sum minus the current element. This eliminates the need to construct explicit prefix and suffix arrays, reducing auxiliary space to `O(1)`.

## Questions that lead there

1. For an index `i`, how are the sum of elements before `i`, the element at `i`, and the sum of elements after `i` related to the total sum?
2. If you maintain a running left sum, can you determine the right sum in `O(1)` time?
3. What is the value of the left sum at index 0?
4. What is the value of the right sum at the last index?
5. Which elements does the right sum at index `i` cover, and is `nums[i]` one of them?

## Traps

- **Omitting absolute value.** Forgetting that the difference is absolute yields negative numbers on `two-elements`.
- **Including the current element.** Adding the current number to the left sum before computing the right sum produces wrong values on `large-center-element`.
- **Single element arrays.** Failing to handle single-element inputs where both sums are zero fails on `single-element`.
- **Counting the current element on the right.** Taking the right sum as the total minus the left sum leaves `nums[i]` in it, which fails on `two-elements`.

## Prerequisites

- Array traversal.
- Prefix sums and running totals.
