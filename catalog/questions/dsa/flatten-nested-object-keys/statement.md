You are given `text`, a string holding one JSON object. Each value in it is an integer, a string, `true`, `false`, `null`, or another object.

Flatten the object. For every value that is not an object (a leaf), write one entry `path=value`:

- `path` is the keys from the top object down to the leaf, joined with dots. A leaf in the top object has just its own key as its path.
- `value` is the leaf exactly as it is written in `text`. A string keeps its double quotes: a key `k` holding the string `"7"` gives `k="7"`, and holding the number `7` gives `k=7`. `true`, `false` and `null` are written as those words.

Objects never appear in the answer. An empty object, nested or at the top, gives no entries.

Return the entries in the order their leaves appear in `text`.

## Constraints

- `text` is a valid JSON object with at most `3 * 10^5` characters. It has no arrays.
- Spaces, tabs and line breaks may appear between any two tokens.
- Each key is 1 to 10 characters, each a lowercase letter, a digit or `_`. Keys in the same object are distinct.
- Each string value has at most 20 characters, all printable ASCII other than `"` and `\`. It may be empty.
- Each integer is between `-10^9` and `10^9`, written without leading zeros or a plus sign.
- Objects nest at most `1000` deep, counting the top object as depth `1`.
- There are at most `10^4` leaves, and the answer has at most `2 * 10^6` characters in all.
