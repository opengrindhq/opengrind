You are given a string `s` and a list of words. Count the entries of `words` that can be made from `s` by deleting letters.

You may delete any letters of `s`, or none. The letters that remain keep their order. Every word starts again from the whole of `s`.

<figure data-figure="question"></figure>

For example, `hk` can be made from `hook` by deleting the two `o`s. `kh` cannot, because no `h` comes after the `k`.

The same word may be listed more than once. Each entry counts separately.

Return the number of entries that can be made from `s`.

## Constraints

- `1 <= s.length <= 5 * 10^4`
- `1 <= words.length <= 5000`
- `1 <= words[i].length <= 50`
- `s` and every `words[i]` consist only of lowercase English letters.
