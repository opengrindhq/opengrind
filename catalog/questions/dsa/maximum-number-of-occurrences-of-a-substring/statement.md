You are given a string `s` made of lowercase English letters.

Pick a piece of `s`, meaning a run of consecutive characters. The piece must use at most `max_letters` different letters, and its length must be between `min_size` and `max_size`, inclusive.

Count how many times the chosen piece appears in `s`. Occurrences may overlap: in `xxx`, the piece `xx` appears twice.

Return the largest count that any one piece reaches.

## Constraints

- `1 <= s.length <= 10^5`
- `1 <= max_letters <= 26`
- `1 <= min_size <= max_size <= min(26, s.length)`
- `s` consists of lowercase English letters only.
