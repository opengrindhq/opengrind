Some text is written in a shorthand: `k[text]` stands for the text inside the square brackets, repeated `k` times in a row. A group like this can sit inside another group. Letters outside any brackets appear once, where they stand.

Given such a string `s`, return the plain text it stands for.

<figure data-figure="question"></figure>

The input is always well formed. Every opening bracket has its count right before it and a matching closing bracket, and digits appear only in counts.

## Constraints

- `1 <= s.length <= 30`
- `s` holds only lowercase letters, digits and square brackets
- every pair of brackets holds at least one character
- every count is between `1` and `300`
- the decoded text has at most `10^5` characters
