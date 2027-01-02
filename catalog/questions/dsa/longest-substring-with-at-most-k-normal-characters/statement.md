You are given a string `s` of lowercase letters and a list `is_normal` of the same length. The character at position `i` is normal when `is_normal[i]` is true, and special when it is false.

<figure data-figure="question"></figure>

Return the length of the longest substring of `s` that contains at most `k` normal characters. A substring is a run of characters that sit next to each other. It can hold any number of special characters.

If `k` is 0 and every character is normal, return 0.

## Constraints

- `1 <= s.length <= 10^5`
- `is_normal.length == s.length`
- `0 <= k <= 10^5`
