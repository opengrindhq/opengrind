You get a string `s` made of lowercase letters and round brackets. Every `(` has a matching `)`. Each bracket pair holds one non-empty key, and brackets never nest inside each other.

You also get `knowledge`, a list of `[key, value]` pairs. Each key appears at most once in `knowledge`.

Turn every bracket pair in `s` into text. If the pair's key appears in `knowledge`, the pair becomes that key's value. If the key is missing, the pair becomes a single question mark `?`. Letters outside the brackets stay as they are, and the brackets themselves disappear.

Return the resulting string.

## Constraints

- `1 <= s.length <= 10^5`
- `0 <= knowledge.length <= 10^5`
- Each entry of `knowledge` is a `[key, value]` pair
- `1 <= key.length, value.length <= 10`
- `s` contains only lowercase English letters and the round brackets `(` and `)`
- Every `(` in `s` has a matching `)`, and every key inside a pair is non-empty
- There are no nested bracket pairs in `s`
- Every key in `knowledge` is unique, and keys and values contain only lowercase English letters
