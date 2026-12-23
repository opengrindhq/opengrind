You are given a text `s` and a list `words`. All the words in the list have the same length, and a word may be listed more than once.

A joined run is all the words written one after another with nothing between them, in any order. Each word is used exactly as many times as it is listed.

Return every index of `s` where a joined run starts. The indices may be in any order.

<figure data-figure="question"></figure>

Runs may overlap. If there is no run, return an empty list. The words together may be longer than `s`; then the list is empty too.

## Constraints

- `1 <= s.length <= 10^4`
- `1 <= words.length <= 5000`
- `1 <= words[i].length <= 30`
- All words have the same length.
- `s` and every word in `words` contain only lowercase English letters.
