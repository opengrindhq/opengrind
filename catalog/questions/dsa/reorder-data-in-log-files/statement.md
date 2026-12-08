Each log line is a string. It starts with an identifier, then one space, then one or more words. Every line is one of two kinds:

- A word line: every word after the identifier is made of lowercase English letters.
- A number line: every word after the identifier is made of digits.

Reorder the lines so that:

1. Every word line comes before every number line.
2. Word lines are ordered by their text, meaning everything after the identifier, compared as ordinary strings. If two word lines have the same text, the one with the smaller identifier comes first.
3. Number lines keep the order they had in the input.

Return the reordered list.

## Constraints

- `1 <= logs.length <= 100`
- `3 <= logs[i].length <= 100`
- Each identifier is unique and contains only lowercase letters and digits.
- Words are separated by a single space.
- Each line has an identifier and at least one word after it.
