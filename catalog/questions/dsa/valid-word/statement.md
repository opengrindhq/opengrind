You are given a string `word`. Decide whether it is valid. A word is valid when all of these hold:

- It has at least three characters.
- Every character is a digit from 0 to 9, or an English letter in upper or lower case. Any other symbol makes the word invalid.
- It contains at least one vowel. The vowels are `a`, `e`, `i`, `o` and `u`, in either case.
- It contains at least one consonant. Consonants are the letters that are not vowels, so digits never count as consonants.

Return `true` if the word is valid, and `false` otherwise.

## Constraints

- `1 <= word.length <= 20`
- `word` contains only English letters, digits, and the symbols `@`, `#` and `$`.
