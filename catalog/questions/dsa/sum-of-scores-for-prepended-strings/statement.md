The string `s` has `n` letters. Build it one letter at a time, adding each new letter to the front. Call the string after `i` letters `t_i`. So `t_i` is always the last `i` letters of `s`, and the last one, `t_n`, is `s` itself.

<figure data-figure="question"></figure>

The score of `t_i` is the length of the longest prefix it shares with `s`: how many letters agree, counting from the front of both, before the first that differs. If the first letters differ, the score is `0`.

Return the sum of the scores of `t_1`, `t_2`, ..., `t_n`.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters.
