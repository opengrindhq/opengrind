Picture the lowercase alphabet repeated forever, with no start or end: `...abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyzabc...`. After `z` comes `a` again. Any piece of this endless string is a valid piece, such as `xyz`, `za` or `bcd`. A single letter is a valid piece too.

Given a string `s`, count the distinct non-empty substrings of `s` that are valid pieces. Two substrings count as one if they have the same text, even if they appear in several places in `s`.

Return that count.

## Constraints

- `1 <= s.length <= 10^5`
- `s` consists of lowercase English letters.
