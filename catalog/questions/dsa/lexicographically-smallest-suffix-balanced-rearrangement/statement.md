You are given a string `s` of lowercase letters and an integer `k`. Rearrange the letters of `s`, using each letter exactly as often as `s` does.

A rearrangement is good when every suffix of it keeps the letter counts close together. A suffix is the last few letters of a string, and the whole string counts as one too. In each suffix, take any two different letters that appear in `s`. Their counts there must differ by at most `k`. A letter missing from the suffix counts as zero.

<figure data-figure="question"></figure>

Return the good rearrangement that comes first in dictionary order. If there is none, return the string `"-1"`.

## Constraints

- `1 <= s.length <= 30`
- `s` has at most 4 different letters
- `0 <= k <= 30`
