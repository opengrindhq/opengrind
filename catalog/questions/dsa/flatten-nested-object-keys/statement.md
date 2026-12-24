You are given `text`, a string holding one JSON object. Each value in it is an integer, a string, `true`, `false`, `null`, or another object. A value that is not an object is called a leaf.

Return a list with one entry, `path=value`, for each leaf:

- `path` is the keys from the top object down to the leaf, joined with dots. A leaf in the top object has only its own key.
- `value` is the leaf exactly as it is written in `text`. A string keeps its double quotes, so the string `"7"` and the number `7` give different entries.

<figure data-figure="question"></figure>

List the entries in the order their leaves appear in `text`. An empty object has no leaves, so it gives no entry. If there are no leaves at all, return an empty list.

## Constraints

- `text` is a valid JSON object with at most `3 * 10^5` characters. It has no arrays.
- Spaces, tabs and line breaks may appear between any two tokens (a brace, a colon, a comma, a key or a value).
- Each key is 1 to 10 characters, each a lowercase letter, a digit or `_`. Keys in the same object are distinct.
- Each string value has at most 20 characters, all printable ASCII other than `"` and `\`. It may be empty.
- Each integer is between `-10^9` and `10^9`, written without leading zeros or a plus sign.
- Objects nest at most `1000` deep, counting the top object as depth `1`.
- There are at most `10^4` leaves, and the answer has at most `2 * 10^6` characters in all.
