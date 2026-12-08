You are given a string `s` and a list of `words`. Every word in the list is different from the others.

For each word, decide whether it appears inside `s` as a run of consecutive characters. Matching is case-sensitive, so a capital letter in `s` does not match a lowercase letter in the word. A word may appear inside a longer run of letters, even in the middle of a longer word. The text `s` may contain spaces, but a word never contains a space.

Return a list of booleans. Entry `i` is true when `words[i]` appears in `s`, and false when it does not.

## Constraints

- `1 <= len(s) <= 1000`
- `1 <= len(words) <= 1000`
- `1 <= len(words[i]) <= 10`
- `s` contains only letters and spaces.
- Each word contains only letters, and all words are distinct.
