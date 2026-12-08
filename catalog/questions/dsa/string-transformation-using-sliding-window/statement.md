You are given a string `s` of lowercase letters and an integer `k`.

Build a new string by repeating this step until `s` is used up. Look at the first `k` characters still left in `s`. Take the smallest of them, remove it from `s`, and append it to the new string.

When fewer than `k` characters are left, append those remaining characters to the new string in sorted order.

Return the new string.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the lowercase letters `a` to `z`
- `1 <= k <= 10^5`
