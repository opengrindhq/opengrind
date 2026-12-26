You are given a string `word`. Decide whether it is valid. A word is valid when all of these hold:

- It has at least three characters.
- Every character is a digit from 0 to 9, or an English letter in upper or lower case. A symbol makes the word invalid.
- It contains at least one vowel. The vowels are `a`, `e`, `i`, `o` and `u`, in either case.
- It contains at least one consonant. A consonant is any English letter that is not a vowel, so `y` is a consonant and a digit is not.

Return `true` if the word is valid, and `false` otherwise.

<figure data-figure="question"></figure>

## Constraints

- `1 <= word.length <= 20`
- `word` contains only English letters, digits, and the symbols `@`, `#` and `$`.
