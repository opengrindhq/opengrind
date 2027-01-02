You are given a line of text. Return the first word that has the greatest even length.

A word is a run of lowercase letters. One or more spaces sit between words, and the text may begin or end with spaces.

<figure data-figure="question"></figure>

- Only words with an even number of letters count. A longer word with an odd number of letters is ignored.
- If several words share the greatest even length, return the one that comes first.
- If no word has an even length, return `"00"`. This includes a text with no words at all.

## Constraints

- `1 <= text.length <= 10^5`
- `text` contains only lowercase English letters and spaces.
