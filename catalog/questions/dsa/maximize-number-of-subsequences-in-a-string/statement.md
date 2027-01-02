You have a string `text` and a `pattern` of exactly two letters. The two letters may be the same.

Add exactly one letter to the text. It must be one of the pattern's two letters. You may put it anywhere, including before the first letter or after the last one.

A copy of the pattern is a pair of positions, one before the other. The earlier position holds the pattern's first letter, and the later one holds its second letter. The two positions don't have to be next to each other, and one position can be part of many copies. In other words, a copy is a subsequence equal to the pattern.

<figure data-figure="question"></figure>

Return the most copies of the pattern the new text can hold. The answer may not fit in 32 bits.

## Constraints

- `1 <= text.length <= 10^5`
- `pattern.length == 2`
- `text` and `pattern` contain only lowercase English letters.
