You get an encoded string `s` and an integer `k`. Decode `s` onto an empty tape, reading one character at a time from the left:

- A letter goes on the end of the tape.
- A digit `d` repeats the tape: it now holds `d` copies, one after another, of what it held before.

<figure data-figure="question"></figure>

Return the letter at position `k` of the finished tape, as a one-character string. Positions start at 1.

## Constraints

- `2 <= s.length <= 100`
- `s` starts with a lowercase letter, and every other character is a lowercase letter or a digit from `2` to `9`
- `1 <= k <= 10^9`
- The finished tape has at most `2^63 - 1` letters
- `k` is at most the length of the finished tape
