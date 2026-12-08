You have a `text` and a `pattern` of exactly two letters. Add one letter to the text. The letter must be the pattern's first letter or its second letter, and you may put it at any position, including before the first letter of the text or after the last one.

A copy of the pattern in a text is a pair of positions, the first one before the second, where the letter at the first position is the pattern's first letter and the letter at the second position is the pattern's second letter. Look at how many of these pairs the new text holds.

Return the most copies of the pattern you can make by adding one letter.

## Constraints

- `1 <= text.length <= 10^5`
- `pattern.length == 2`
- `text` and `pattern` contain only lowercase English letters.
