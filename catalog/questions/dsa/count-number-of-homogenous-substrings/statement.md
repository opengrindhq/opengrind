A string is *uniform* when all of its letters are the same. (Another word for this is *homogenous*.) Given a string `s`, count its uniform substrings.

A substring is one or more neighbouring letters of `s`. A single letter is uniform. Two substrings at different places are counted separately, even when they hold the same letters.

The count can be very large, so return it modulo 1,000,000,007.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters.
