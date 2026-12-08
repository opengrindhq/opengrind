Consider a string `s`. A robot begins with an empty holding area `t`, and it keeps taking one of these two actions until both `s` and `t` are empty:

- Take the first letter of `s` and place it at the end of `t`.
- Take the last letter of `t` and write it on paper.

Return the smallest string the robot can write on paper. Compare strings the usual dictionary way, letter by letter.

## Constraints

- `1 <= s.length <= 10^5`
- `s` consists of lowercase English letters only.
