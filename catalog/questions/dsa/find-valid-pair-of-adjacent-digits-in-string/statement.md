You are given a string `s` made only of the digits `1` to `9`.

Two digits next to each other form a pair. A pair is **valid** when both of these hold:

- Its two digits are different.
- Each of its digits appears in the whole string exactly as many times as its own value. A `4` must appear four times, and a `1` must appear once.

Return the first valid pair from the left, as a string of two characters. If no pair is valid, return an empty string.

<figure data-figure="question"></figure>

## Constraints

- `2 <= s.length <= 100`
- `s` contains only the digits `1` to `9`.
