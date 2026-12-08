You get an encoded string `s` and a position `k`. Decode `s` onto a tape, reading it one character at a time from the left:

- A letter is added to the end of the tape.
- A digit `d` repeats the whole tape so far, so that the tape ends up holding `d` copies of what it held before.

Return the letter at position `k` of the finished tape. Positions start at 1.

## Constraints

- `2 <= s.length <= 100`
- `s` starts with a lowercase letter, and every other character is a lowercase letter or a digit from `2` to `9`
- `1 <= k <= 10^9`
- The finished tape has at most `2^63 - 1` letters
- `k` is at most the length of the finished tape
