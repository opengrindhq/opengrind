You are given a string `s` and a list of `words`. Wrap every part of `s` that matches a word in bold tags: write `<b>` before the part and `</b>` after it.

Every place where a word appears counts, and two matches may overlap.

<figure data-figure="question"></figure>

If two bold parts overlap, or touch with no gap between them, they become one bold part with a single pair of tags. Characters that no word covers stay as they are.

Return the resulting string. If no word appears in `s`, that is `s` unchanged.

## Constraints

- `1 <= s.length <= 1000`
- `1 <= words.length <= 100`
- `1 <= words[i].length <= 10`
- `s` and `words[i]` consist of lowercase English letters.
- A word may be longer than `s`, and the same word may be listed more than once.
