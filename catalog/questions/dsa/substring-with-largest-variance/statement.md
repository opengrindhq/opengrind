The variance of a substring is the largest difference between how many times two of its letters occur in it. Both letters must occur in that substring. Using the same letter for both gives a difference of 0, so a substring with only one kind of letter has variance 0.

Given a string `s` of lowercase English letters, return the largest variance of any substring of `s`. A substring is a run of consecutive characters.

## Constraints

- `1 <= s.length <= 10^4`
- `s` contains only lowercase English letters
