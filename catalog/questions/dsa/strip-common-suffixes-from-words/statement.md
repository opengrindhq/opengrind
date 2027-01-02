You are given `text`, a string of lowercase words separated by single spaces.

For each word, check whether it ends with `ing`, `ed` or `ly`. If it does, and at least one letter comes before that ending, remove the ending. Otherwise leave the word unchanged. Each word loses at most one ending, and what is left need not be a real word.

Return the new text with the same words in the same order, still separated by single spaces.

<figure data-figure="question"></figure>

## Constraints

- `1 <= len(text) <= 10^5`
- `text` holds only lowercase letters and single spaces
- `text` has no leading or trailing spaces, and every word has at least one letter
