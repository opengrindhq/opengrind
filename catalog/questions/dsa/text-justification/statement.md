Given a list of `words` and a line width `max_width`, lay the words out in order as lines of text. Every line must be exactly `max_width` characters long. Return the lines.

Put as many words on each line as fit, with at least one space between neighbours. Then add spaces to reach `max_width`:

- **A line with several words** gets its spaces between the words, shared as evenly as possible. If they don't divide evenly, the gaps on the left get one more space than the gaps on the right.
- **A line with one word** has the word at the left and the spaces after it.
- **The last line** has single spaces between its words, and the rest of its spaces at the right end.

The picture shows the fourth example, with the spaces tinted.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 300`
- `1 <= words[i].length <= 20`
- Each word holds only English letters and symbols, with no spaces.
- `1 <= max_width <= 100`
- `words[i].length <= max_width`
