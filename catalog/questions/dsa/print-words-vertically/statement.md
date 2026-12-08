You are given a string `s` of words written in capital letters. Words are separated by single spaces.

Stack the words side by side, one word per column, with the first word on the left. Read the grid from the top: the first row holds the first letter of every word, the second row holds the second letter of every word, and so on, until the longest word runs out.

Where a word has no letter for a row, put a space in its column. Then remove the spaces at the end of each row.

Return the rows from top to bottom.

## Constraints

- `1 <= s.length <= 200`
- `s` contains only uppercase English letters and spaces.
- Words are separated by exactly one space.
