Given a list of `words` and a line width `max_width`, lay the words out as lines that are each exactly `max_width` characters long, fully justified.

Fill each line as far as it will go: put as many words on it as fit, with a single space between neighbouring words. Then add spaces so the line is exactly `max_width` long:

- On a line with more than one word, spread the spare spaces between the words as evenly as possible. If they do not divide evenly, the gaps on the left get the extra spaces.
- On a line with one word, put the word at the left and pad with spaces on the right.

The last line is different. It is left-justified: single spaces between its words, then spaces on the right to reach `max_width`.

A word is a run of characters with no spaces. Every word is non-empty and no longer than `max_width`.

## Constraints

- `1 <= words.length <= 300`
- `1 <= words[i].length <= 20`
- Each word has only English letters and symbols, and no spaces.
- `1 <= max_width <= 100`
- `words[i].length <= max_width`
