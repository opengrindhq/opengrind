## Maintain prefix minimum

We are looking for a pair `(i, j)` with `i < j` and `nums[i] < nums[j]` that maximizes `nums[j] - nums[i]`.

If we fix the right index `j`, the quantity `nums[j] - nums[i]` is maximized when `nums[i]` is as small as possible among all positions `i < j`. That is, the optimal left partner for any element `nums[j]` is simply the minimum element in the prefix `nums[0 ... j - 1]`.

As we iterate through the array from left to right, we can track `min_val`, the minimum element seen so far. For each element `x = nums[j]`:
1. If `x > min_val`, this pair satisfies `nums[i] < nums[j]`. We calculate the candidate difference `x - min_val` and update our running maximum `best`.
2. Otherwise, `x <= min_val`, so `x` becomes the new minimum value for subsequent elements.

If no strictly increasing pair is found after inspecting all elements, we return `-1`.

### Walkthrough

Consider `nums = [6, 2, 8, 3]` (Example 1):
1. Start with `min_val = 6`, `best = -1`.
2. Inspect `x = 2`: `2 <= 6`, so update `min_val = 2`.
3. Inspect `x = 8`: `8 > 2`, difference is `8 - 2 = 6`. Update `best = 6`.
4. Inspect `x = 3`: `3 > 2`, difference is `3 - 2 = 1`. `best` remains 6.
5. Return `best = 6`.

### Complexity

- Time: O(n), where `n` is the number of elements in `nums`. We perform a single linear scan through the array with constant-time updates at each element.
- Space: O(1), maintaining only two scalar variables.
