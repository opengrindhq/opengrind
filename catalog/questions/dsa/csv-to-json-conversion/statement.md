Given the text of a CSV file, convert it to a JSON string.

The first line is the header. It names the keys. Every later line is a data row, and each data row becomes one object. Fields are separated by commas, and each row has the same number of fields as the header.

Each object uses the header names as its keys, in header order, with the row's fields as its values. Every value is a string, even when it looks like a number. An empty field gives an empty string.

Return one string holding a JSON array, written without any spaces:
- The array starts with `[` and ends with `]`, and its objects are separated by one comma.
- Each object starts with `{`, holds `"key":"value"` pairs separated by commas, and ends with `}`.
- If there are no data rows, the result is `[]`.

Lines are separated by a newline character. Blank lines are ignored, including one at the end of the text. Fields never contain commas, double quotes or line breaks, so no escaping is needed.

## Constraints

- `1 <= text.length <= 100,000`
- The first line is never blank and has at least one name.
- Every data row has exactly as many fields as the header.
