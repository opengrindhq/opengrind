## Check every pair

Take each pair of positions `i < j` and test the condition directly, reversing the two values as needed. The test is simple and correct, but there are about 5 billion pairs when the array holds 100,000 values. That is O(n²) time and O(1) space, which is too slow.

## Group by the difference from the reversal

Move the terms of the condition around. Putting everything that belongs to `i` on one side and everything that belongs to `j` on the other gives

`nums[i] - rev(nums[i]) = nums[j] - rev(nums[j])`.

So each value has a key, `nums[i] - rev(nums[i])`, and two positions form a nice pair exactly when their keys match. Count how many positions share each key. A group of `c` positions with the same key contributes `c * (c - 1) / 2` pairs. Add these up and reduce the total modulo 1,000,000,007.

The keys can be negative. A value with trailing zeros reverses to a number with leading zeros, which are dropped: `rev(340)` is 43. This takes one pass to build the counts and one pass over the groups: O(n) time and O(n) space for the map.

Walk-through on `nums = [100, 1, 0, 7, 70, 17, 71, 10]`. The keys are 99, 0, 0, 0, 63, -54, 54 and 9. The key 0 appears three times, for the values 1, 0 and 7. Those three give 3 * 2 / 2 = 3 nice pairs, and every other key appears once. The answer is 3.
