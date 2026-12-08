You are given a list of lowercase words, `words`, and two positions, `left` and `right`.

A word is a vowel string when it starts with a vowel and ends with a vowel. The vowels are `a`, `e`, `i`, `o` and `u`. A one-letter word is a vowel string when that letter is a vowel.

Return how many of the words from position `left` to position `right` are vowel strings. Both ends of the range are included.

## Constraints

- `1 <= words.length <= 1000`
- `1 <= words[i].length <= 10`
- `words[i]` consists of only lowercase English letters.
- `0 <= left <= right < words.length`
