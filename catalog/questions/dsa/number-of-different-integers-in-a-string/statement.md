You are given a string `word` of digits and lowercase letters.

Each unbroken run of digits is one integer. A run ends at a letter or at the end of the word. So `ab12cd3` holds two integers, 12 and 3.

Leading zeros don't change an integer: `007` and `7` are the same one, and `00` is 0.

Return how many different integers `word` holds. If it has no digits, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= word.length <= 1000`
- `word` contains only digits and lowercase English letters.
- A run may be too long to fit in a 64-bit integer.
