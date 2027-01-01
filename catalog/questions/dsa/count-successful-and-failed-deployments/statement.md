You get a list of deployment results. Each entry is the text of one record, and the text should be JSON.

- An entry is **successful** if it is a JSON object whose only member is `"status"` with the value `"success"`.
- An entry is **failed** if it is a JSON object whose only member is `"status"` with the value `"failed"`.
- Every other entry is **invalid**. That includes empty text, text that is not JSON, and objects with other members, a repeated `"status"` or another value.

Spaces, tabs and line breaks may come before, after and between the JSON tokens (the braces, the colon and the quoted words). Upper and lower case matter. The key and the value are compared as written in the text, so an escape sequence such as `\u0065` in place of a letter makes the entry invalid.

Return three counts as a list, in this order: successful, failed, invalid.

<figure data-figure="question"></figure>

## Constraints
- `1 <= entries.length <= 10^5`
- Each entry has at most 100 characters and may be empty.
- Entries can contain spaces, tabs, line breaks and letters outside plain English.
