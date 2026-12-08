A string is *uniform* when all of its letters are the same. Given `s`, count its uniform substrings.

A substring is a block of consecutive letters of `s`. Every place a block starts and ends is its own substring, so a letter that appears three times in a row gives you several blocks, and each one counts, even when two blocks have the same text.

Report the count modulo 1,000,000,007, because the number can get very large.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters.
