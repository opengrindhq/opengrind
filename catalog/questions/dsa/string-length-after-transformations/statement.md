You are given a string `s` of lowercase letters, an integer `t`, and an array `nums` of 26 integers, one for each letter. Index 0 is `a` and index 25 is `z`.

One transformation replaces every letter of the string at the same time. The letter with index `c` turns into the next `nums[c]` letters after it in the alphabet. The alphabet wraps around, so the letter after `z` is `a`. For example, if `nums[1] = 2`, then `b` turns into `cd`. If `nums[25] = 2`, then `z` turns into `ab`.

<figure data-figure="question"></figure>

Apply exactly `t` transformations to `s`. Return the length of the final string, modulo `10^9 + 7`.

## Constraints

- `1 <= s.length <= 10^5`
- `s` consists only of lowercase English letters.
- `1 <= t <= 10^9`
- `nums.length == 26`
- `1 <= nums[i] <= 25`
