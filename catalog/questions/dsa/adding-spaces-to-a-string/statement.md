You are given a string `s` and a list of positions, `spaces`. Each position names one character of `s`, counting from 0. Put one space directly before each named character, and return the new string.

<figure data-figure="question"></figure>

A position always counts characters in `s` as it was given. The spaces you add do not change what a position means. Position 0 puts a space before the first character, so the result can start with a space.

## Constraints

- `1 <= s.length <= 3 * 10^5`
- `1 <= spaces.length <= 3 * 10^5`
- `0 <= spaces[i] <= s.length - 1`
- `s` has only lowercase and uppercase English letters.
- `spaces` is strictly increasing, so no position repeats.
