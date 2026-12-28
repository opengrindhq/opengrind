You are given a string `s` of words in capital letters, with one space between words.

Write the words downwards, side by side. Each word gets its own column, in the order the words appear, and all of them start at the top. Return the rows of this grid as strings, from top to bottom.

- The first row holds the first letter of every word, the second row holds the second letters, and so on. There are as many rows as the longest word has letters.
- Where a word has no letter for a row, put a space in its column.
- Remove the spaces at the end of each row. Keep the spaces before a letter.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 200`
- `s` contains only uppercase English letters and spaces.
- There is exactly one space between words, and none at the start or end of `s`.
