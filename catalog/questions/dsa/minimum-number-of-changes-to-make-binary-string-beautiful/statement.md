You are given a string `s` of `0`s and `1`s. Its length is even.

A string is beautiful if you can cut it into one or more pieces so that:

- every piece has an even length, and
- all the characters in a piece are the same, all `0`s or all `1`s.

The pieces follow each other and use every character once. Different pieces may hold different digits and have different lengths.

One flip turns a `0` into a `1`, or a `1` into a `0`. You may flip any characters you like.

<figure data-figure="question"></figure>

Return the smallest number of flips that makes `s` beautiful. Return `0` if it already is.

## Constraints

- `2 <= s.length <= 10^5`
- `s.length` is even.
- `s[i]` is either `0` or `1`.
