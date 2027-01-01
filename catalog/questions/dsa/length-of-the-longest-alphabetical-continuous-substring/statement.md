You are given a string `s` of lowercase English letters.

Call a string alphabetical when each letter is exactly one step after the letter before it in the alphabet. So `mno` is alphabetical, but `mnq` is not. The alphabet does not wrap around: `a` never follows `z`. A single letter is alphabetical on its own.

<figure data-figure="question"></figure>

Return the length of the longest substring of `s` that is alphabetical. A substring is a stretch of letters that sit next to each other in `s`.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters.
