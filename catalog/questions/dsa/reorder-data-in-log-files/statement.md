You are given a list of log lines, `logs`. Each line starts with an identifier, then a space, then its text: one or more words. Every line is one of two kinds:

- A word line: every word of the text is made of lowercase English letters.
- A number line: every word of the text is made of digits.

Return the lines in this order:

1. All word lines come before all number lines.
2. Word lines are ordered by their text, compared as strings. A text that is the start of another, such as `go` and `go go`, comes first.
3. Word lines with the same text are ordered by their identifiers, also compared as strings, so `k101` comes before `k12`.
4. Number lines keep the order they have in the input.

<figure data-figure="question"></figure>

## Constraints

- `1 <= logs.length <= 100`
- `3 <= logs[i].length <= 100`
- Each identifier is unique and contains only lowercase letters and digits. It may start with a digit.
- Words are separated by a single space.
- Each line has an identifier and at least one word after it.
