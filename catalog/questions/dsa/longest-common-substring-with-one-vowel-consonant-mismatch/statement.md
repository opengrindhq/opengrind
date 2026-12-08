Two strings `s` and `t` are given. Find the longest substring of `s` that can be matched against a substring of `t` of the same length, where the two substrings agree letter for letter except at most one position.

A single mismatch is allowed only when both letters are vowels or both are consonants. Vowels are `a`, `e`, `i`, `o` and `u`; every other letter is a consonant. A pair such as `a` and `e`, or `b` and `d`, may be the one mismatch. A pair such as `a` and `b` may not appear inside a match at all.

Return the length of the longest such match. If no pair of letters, one from `s` and one from `t`, is allowed to match (every such pair is a vowel against a consonant), return 0.

## Constraints

- `1 <= len(s) <= 1000`
- `1 <= len(t) <= 1000`
- `s` and `t` contain only lowercase English letters.
