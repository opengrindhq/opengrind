A string is *wonderful* when at most one of its letters appears an odd number of times. `bbc` is wonderful, because only `c` does. `ab` is not, because both letters do.

Given a string `word`, return how many of its substrings are wonderful. A substring is one or more consecutive letters of the word. If the same letters appear at two places, count each place.

<figure data-figure="question"></figure>

The answer can be too large for a 32-bit integer.

## Constraints

- `1 <= word.length <= 10^5`
- `word` holds only the lowercase letters `a` to `j`.
