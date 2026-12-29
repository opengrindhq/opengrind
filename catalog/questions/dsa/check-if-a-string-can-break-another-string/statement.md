You are given two strings, `s1` and `s2`, of the same length.

A string `x` breaks a string `y` of the same length when, at every position, the letter of `x` is the same as the letter of `y` or later in the alphabet.

You may rearrange the letters of either string in any way. Return `true` if some rearrangement of `s1` breaks some rearrangement of `s2`, or some rearrangement of `s2` breaks some rearrangement of `s1`. Otherwise return `false`.

<figure data-figure="question"></figure>

## Constraints

- `s1.length == s2.length`
- `1 <= s1.length <= 10^5`
- `s1` and `s2` contain only lowercase English letters.
