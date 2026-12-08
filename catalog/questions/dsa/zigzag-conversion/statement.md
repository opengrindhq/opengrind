Write the characters of `s` in a zigzag down a column of rows. The first character goes in the top row. Each next character goes one row lower, until the bottom row is reached. Then the zigzag turns and climbs back up, one row per character, until the top row is reached, and it turns again. Keep going until every character is placed.

Read the result one row at a time, from the top row to the bottom row, and join everything into one string. Return that string.

When there is only one row, the zigzag never moves, so the string is returned as it is.

## Constraints

- `1 <= s.length <= 1000`
- `s` uses only English letters (lower or upper case), `,` and `.`.
- `1 <= num_rows <= 1000`
