You are given a string `s` of lowercase letters `a` to `z`, and a list `is_normal` of the same length. Position `i` holds the character `s[i]`. It is normal when `is_normal[i]` is true, and special when it is false.

Return the length of the longest substring of `s` that contains at most `k` normal characters. A substring is a run of characters that sit next to each other. The answer can be 0, when no character can be used.

## Constraints

- `1 <= s.length <= 10^5`
- `is_normal.length == s.length`
- `0 <= k <= 10^5`
