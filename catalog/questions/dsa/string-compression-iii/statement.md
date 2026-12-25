You get a word made only of lowercase letters. Encode it as counts and letters, starting with an empty result.

1. Look at the start of what is left of the word. Take the longest stretch of one repeated letter there, but never more than nine letters.
2. Add the length of that stretch to the end of the result as a digit, then the letter.
3. Remove the stretch from the word. Repeat until the word is empty.

Return the result.

<figure data-figure="question"></figure>

## Constraints

- `1 <= word.length <= 2 * 10^5`
- `word` consists only of lowercase English letters
