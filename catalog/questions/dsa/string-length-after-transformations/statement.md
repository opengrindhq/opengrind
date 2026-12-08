You are given a string `s` of lowercase letters, an integer `t`, and an array `nums` with 26 numbers, one for each letter from `a` to `z`. Letter `a` is index 0 and letter `z` is index 25.

One transformation replaces every letter of the string at once. A letter at index `c` turns into the next `nums[c]` letters after it in the alphabet, and the alphabet wraps around, so the letter after `z` is `a`. For example, if `nums[1] = 2`, then `b` turns into `cd`. If `nums[25] = 2`, then `z` turns into `ab`.

Apply exactly `t` transformations to `s`. Return the length of the final string, modulo `10^9 + 7`.

## Constraints

- `1 <= s.length <= 10^5`
- `s` consists only of lowercase English letters.
- `1 <= t <= 10^9`
- `nums.length == 26`
- `1 <= nums[i] <= 25`
