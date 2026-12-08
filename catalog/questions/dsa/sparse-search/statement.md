You are given an array of strings `words` and a string `target`. The non-empty strings in `words` are all different and sorted in increasing alphabetical order, so `ca` comes before `cat`. Empty strings can appear anywhere in the array. They hold a position but are not words, so they never match `target`.

Return the index of `target` in `words`, counting empty strings in the index. Return -1 if `target` is not among the non-empty strings.

## Constraints

- `1 <= words.length <= 10^4`
- Each string in `words` is empty or has at most 20 lowercase letters
- `1 <= target.length <= 20`
- `target` has only lowercase letters
