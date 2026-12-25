You are given a list of words, `words`, and a string of letters, `chars`.

A word is good if it can be spelled with letters taken from `chars`. Each letter in `chars` can be used at most once in that word, and some may be left over.

<figure data-figure="question"></figure>

Each word is judged on its own, so every word starts with all the letters of `chars` again.

Return the total length of all the good words. If the same good word is in the list twice, its length counts twice. If no word is good, return `0`.

## Constraints

- `1 <= words.length <= 1000`
- `1 <= words[i].length <= 100`
- `1 <= chars.length <= 100`
- `words[i]` and `chars` consist of lowercase English letters.
