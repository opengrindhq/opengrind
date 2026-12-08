You are given a target string `s` and a list of words. Build a candidate by taking words from the front of the list, one after another, with no gap between them. If some candidate built this way, using at least one word, matches `s` exactly, then `s` counts as a leading piece of the list.

Return true when `s` is a leading piece of the list, and false otherwise.

## Constraints

- `1 <= words.length <= 100`
- `1 <= words[i].length <= 20`
- `1 <= s.length <= 1000`
- `words[i]` and `s` contain only lowercase English letters.
