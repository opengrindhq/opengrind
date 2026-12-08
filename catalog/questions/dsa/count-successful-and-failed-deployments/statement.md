You get a list of deployment results. Each entry is the text of one record, and the text should be JSON.

An entry is successful if it is a JSON object whose only member is "status" with the string value "success". An entry is failed if its only member is "status" with the string value "failed". Every other entry is invalid. That includes text that is not JSON, JSON that is not an object, objects with other members or other status values, and empty text.

Spaces, tabs and line breaks are allowed around JSON tokens, and the colon may or may not have spaces around it. Values are case-sensitive. The key and the value are compared as written in the text, so an escape sequence such as `\u0065` in place of a letter makes the entry invalid.

Return the three counts as a list: successful, failed, invalid, in that order. The three counts always add up to the number of entries.

## Constraints
- `1 <= entries.length <= 10^5`
- Each entry has at most 100 characters and may be empty.
- Entries can contain spaces, tabs, line breaks and letters outside plain English.
