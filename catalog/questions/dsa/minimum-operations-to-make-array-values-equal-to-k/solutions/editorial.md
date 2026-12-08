### Method: Counting Unique Values Above Target (Optimal)

An operation selects a valid threshold `h` such that all elements strictly greater than `h` are identical, and sets those elements to `h`. This rule leads to two critical observations:

1. **Operations are strictly non-increasing:**
   Replacing elements strictly greater than `h` with `h` decreases their value (`h < nums[i]`). No operation can ever increase an element. Therefore, if any number in the array is already strictly smaller than `k`, it can never reach `k`, and the answer is immediately `-1`.

2. **Each operation eliminates the current maximum distinct value:**
   Because all values greater than `h` must be identical, they must all equal the current maximum value in the array. Setting them to the next largest distinct value merges the highest value into the second highest in a single step.
   Repeating this process reduces the distinct numbers strictly greater than `k` one by one until all elements equal `k`.
   Consequently, the minimum number of operations is exactly the count of unique values in `nums` that are strictly greater than `k`.

#### Walkthrough

For `nums = [8, 3, 8, 6, 3]` and `k = 3`:
- Check minimum value: `min(8, 3, 8, 6, 3) = 3`. Since `3 >= k`, reaching `k` is possible.
- Filter values strictly greater than `k = 3`: `{8, 6}`.
- Count distinct values: there are `2` distinct values (`8` and `6`).
- Step 1 reduces both `8`s to `6` using `h = 6`, giving `[6, 3, 6, 6, 3]`.
- Step 2 reduces all `6`s to `3` using `h = 3`, giving `[3, 3, 3, 3, 3]`.
- Total operations: `2`.

#### Complexity

- **Time Complexity:** `O(n)` where `n = len(nums)` to scan the array and collect unique values strictly greater than `k`.
- **Space Complexity:** `O(n)` auxiliary space to store the set of distinct elements (or `O(1)` space using a fixed boolean array for values up to `100`).
