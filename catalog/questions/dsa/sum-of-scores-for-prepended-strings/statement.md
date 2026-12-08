Build a string one character at a time, adding each new character to the front. Call the string after `i` additions `t_i`. So `t_i` is always the last `i` characters of the final string `s`, and `t_n` is `s` itself.

The score of `t_i` is the length of the longest prefix that `t_i` shares with `s`.

Return the sum of the scores of `t_1`, `t_2`, ..., `t_n`.

## Constraints

- `1 <= s.length <= 10^5`
- `s` is made of lowercase English letters
