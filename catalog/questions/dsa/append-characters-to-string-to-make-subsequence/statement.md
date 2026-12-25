You are given two strings, `s` and `t`, made only of lowercase English letters. You may add letters to the end of `s`.

A subsequence of a string is what remains after deleting zero or more of its letters, keeping the other letters in their original order.

Find the smallest number of letters to add after the last letter of `s`, so that `t` is a subsequence of the lengthened string. Return that number. If `t` is already a subsequence of `s`, it is 0.

<figure data-figure="question"></figure>

A letter may appear more than once in either string, and `t` may be longer than `s`.

## Constraints

- `1 <= s.length, t.length <= 10^5`
- `s` and `t` contain only lowercase English letters.
