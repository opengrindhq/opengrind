You are given a text `s` and a number of rows, `num_rows`. Write the text in a zigzag:

- The first character goes in the top row.
- Each next character goes one column to the right and one row down, until the bottom row.
- Then each goes one row up, until the top row, where the zigzag turns down again.

Read each row from left to right, starting with the top row, and join everything into one string. Return that string.

The picture shows the first example.

<figure data-figure="question"></figure>

With one row, the zigzag can't move, so return `s` as it is. When there are more rows than characters, some rows stay empty.

## Constraints

- `1 <= s.length <= 1000`
- `s` holds only English letters (upper or lower case), digits, `,` and `.`.
- `1 <= num_rows <= 1000`
