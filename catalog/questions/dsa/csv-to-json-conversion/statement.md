Given the text of a CSV file, convert it to a JSON string.

The first line is the header, and it holds the names. Every later line that isn't blank is a row. Commas separate the names in the header and the fields in a row, and every row has exactly as many fields as the header has names.

<figure data-figure="question"></figure>

Each row becomes one object. Its keys are the header's names, in header order, and its values are the row's fields.
- Every value is a string, even when it looks like a number.
- An empty field becomes an empty string.
- Spaces inside a name or a field are kept.

Return one string holding a JSON array of these objects, in row order. Add no spaces of your own:
- The array is `[`, then the objects with one comma between them, then `]`.
- An object is `{`, then its `"key":"value"` pairs with one comma between them, then `}`.
- If there are no rows, return `[]`.

A newline character separates lines. Ignore every blank line, meaning a line with no characters. A newline at the end of the text leaves a blank last line.

Names and fields never contain commas, double quotes, backslashes or newlines, so nothing needs escaping.

## Constraints

- `1 <= text.length <= 100,000`
- The first line is never blank.
- The header's names are all different.
