You are given a string `s` and a list of `words`. Every word in the list is different from the others.

For each word, decide whether it appears in `s` as consecutive characters. It may be inside a longer word. Matching is case-sensitive: a capital letter and its small form are different characters. The text `s` may contain spaces, but a word never does.

<figure data-figure="question"></figure>

Return a list of booleans. Entry `i` is true when `words[i]` appears in `s`, and false when it does not.

## Constraints

- `1 <= len(s) <= 1000`
- `1 <= len(words) <= 1000`
- `1 <= len(words[i]) <= 10`
- `s` contains only letters and spaces.
- Each word contains only letters, and all words are different.
