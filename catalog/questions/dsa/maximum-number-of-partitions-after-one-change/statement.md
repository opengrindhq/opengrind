You are given a string `s` of lowercase letters and an integer `k`.

First, you may change one letter of `s` to any other lowercase letter. You may also leave `s` as it is.

Then `s` is cut into pieces from left to right. Each piece is the longest start of what is left that has at most `k` different letters. Cut it off, and go on with the rest until nothing is left.

Return the largest number of pieces you can get.

In the picture, `s = "abcdcba"` and `k = 2`. With no change, the pieces are `ab`, `cdc` and `ba`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10,000`
- `s` contains only lowercase English letters.
- `1 <= k <= 26`
