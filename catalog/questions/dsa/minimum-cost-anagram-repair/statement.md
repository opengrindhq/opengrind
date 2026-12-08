You have two strings, `s` and `t`, of the same length. You may replace letters in `s`, one position at a time, so that `s` ends up an anagram of `t`: the same letters with the same counts, in any order. Keeping a letter costs nothing.

Replacing a letter costs:
- 1 if the old letter and the new one differ in kind (one is a vowel and the other is a consonant).
- 2 if both are vowels or both are consonants and the letters differ.

The vowels are `a`, `e`, `i`, `o` and `u`. Every other letter is a consonant.

Return the least total cost of the replacements.

## Constraints

- `1 <= s.length == t.length <= 10^5`
- `s` and `t` contain only lowercase English letters.
