Picture the lowercase alphabet repeated forever, with no start or end: `...xyzabcdefghijklmnopqrstuvwxyzabc...`. After `z` comes `a` again. Any piece of this endless string is a valid piece, such as `xyz`, `za` or `bcd`. A single letter is a valid piece too.

Given a string `s`, count the distinct non-empty substrings of `s` that are valid pieces. A substring is a run of neighbouring letters of `s`. Two substrings with the same text count once, even if they stand at different places in `s`.

Return that count.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- `s` consists of lowercase English letters.
