You are given a string `s` and a list of words. Count how many entries of `words` can be made from `s` by deleting some of its letters, keeping the letters that remain in their original order. Each entry counts separately, so a word listed twice counts twice.

For example, `hk` can be made from `hook` by deleting the two o's, but `kh` cannot, because the `k` comes after the `h` in `hook`.

Return the number of entries in `words` that can be made from `s`.

## Constraints

- `1 <= s.length <= 5 * 10^4`
- `1 <= words.length <= 5000`
- `1 <= words[i].length <= 50`
- `s` and every `words[i]` consist only of lowercase English letters.
