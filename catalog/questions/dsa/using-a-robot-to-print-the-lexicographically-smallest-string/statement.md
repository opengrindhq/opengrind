A robot has a string `s`, an empty string `t` as its holding area, and a blank sheet of paper. It repeats these two actions, in any order it likes, until both `s` and `t` are empty:

- **Take:** remove the first letter of `s` and add it to the end of `t`.
- **Write:** remove the last letter of `t` and write it on the paper, after the letters already there.

Return the smallest string the robot can write, in dictionary order.

The picture shows one way to do it for `s = "cab"`. It writes `"abc"`, the smallest string possible.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- `s` has only lowercase English letters. Letters may repeat.
