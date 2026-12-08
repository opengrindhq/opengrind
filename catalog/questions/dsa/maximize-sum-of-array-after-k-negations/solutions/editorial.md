### Method 1: Repeated Minimum Simulation

In each step, the locally optimal choice to maximize the total sum is to find the smallest number in the array and negate it. If the smallest value is negative, negating it makes it positive and increases the sum. If all numbers are non-negative, negating the smallest positive number minimizes the unavoidable loss.

A direct simulation scans all `n` elements at each of the `k` steps to find the minimum value and invert its sign.

- **Time Complexity:** `O(k * n)` because each of the `k` operations requires a linear scan of `n` elements. At these limits this simulation is still acceptable, though sorting is faster and more direct.
- **Space Complexity:** `O(1)` auxiliary space.

### Method 2: Sort and Greedy Scan (Optimal)

We can handle all operations efficiently by sorting the array first:

1. Sort `nums` in ascending order.
2. Iterate through `nums` from left to right. Whenever `nums[i] < 0` and `k > 0`, flip `nums[i]` to positive and decrement `k`.
3. If `k` reaches `0`, all profitable negations were used.
4. If `k > 0` after all negative numbers have been turned positive:
   - If `k` is even, we can negate the same element `k` times without any net effect.
   - If `k` is odd, one negation is unavoidable. We negate the element with the smallest absolute value `min(|nums|)`, subtracting twice its value from the sum.

#### Walkthrough

Consider `nums = [5, 1, 8]` with `k = 1`:
- Sorted array: `[1, 5, 8]`.
- There are no negative numbers, so no negatives are flipped.
- We have `k = 1` remaining (an odd count).
- The minimum element is `1`.
- Total sum before negation is `1 + 5 + 8 = 14`. Negating `1` leaves `5 + (-1) + 8 = 12`.

#### Complexity

- **Time Complexity:** `O(n log n)` to sort the array, followed by `O(n)` to flip negatives and compute the final sum.
- **Space Complexity:** `O(1)` auxiliary space if sorting in place.
