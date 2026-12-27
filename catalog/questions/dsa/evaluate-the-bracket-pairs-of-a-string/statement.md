You get a string `s` made of lowercase letters and round brackets. Every `(` has a matching `)`, and one bracket pair is never inside another. Each pair holds a key of at least one letter.

You also get `knowledge`, a list of `[key, value]` pairs. No key appears twice in it.

Replace every bracket pair in `s`, brackets included:

- If its key is in `knowledge`, write the key's value.
- If not, write a single question mark `?`.

Letters outside the brackets stay as they are.

<figure data-figure="question"></figure>

Return the resulting string.

## Constraints

- `1 <= s.length <= 10^5`
- `0 <= knowledge.length <= 10^5`
- `1 <= key.length, value.length <= 10`
- `s` contains only lowercase English letters and the round brackets `(` and `)`
- Keys and values in `knowledge` contain only lowercase English letters
