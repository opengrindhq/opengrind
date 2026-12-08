You get a word made only of lowercase letters. Encode it as follows, starting with an empty result.

Look at the start of what is left of the word. Take the longest stretch of one letter that begins there, but never more than nine letters. Append its length as a digit, then the letter. Remove that stretch from the word, and repeat until the word is empty.

Return the encoded result.

## Constraints

- `1 <= word.length <= 2 * 10^5`
- `word` consists only of lowercase English letters
