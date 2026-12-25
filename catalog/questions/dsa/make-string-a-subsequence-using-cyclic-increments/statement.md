You are given two strings, `str1` and `str2`. You may bump letters of `str1`, or leave it as it is.

To bump a letter is to move it one step forward in the alphabet. `a` becomes `b`, `b` becomes `c`, and so on. `z` wraps around to `a`. Choose any positions in `str1`, and the letter at each one is bumped once. No letter can be bumped twice.

A subsequence of a string is what remains after deleting zero or more of its letters, keeping the other letters in order.

Return `true` if `str2` can be a subsequence of `str1` after the bumps you choose, and `false` otherwise.

<figure data-figure="question"></figure>

A letter may appear more than once in either string, and `str2` may be longer than `str1`.

## Constraints

- `1 <= str1.length <= 10^5`
- `1 <= str2.length <= 10^5`
- `str1` and `str2` contain only lowercase English letters.
