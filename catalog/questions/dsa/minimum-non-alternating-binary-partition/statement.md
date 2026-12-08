You are given a string `s` made only of `0` and `1` characters, and an integer `frame`.

Cut `s` into pieces that follow each other with no gaps and no overlaps, so every character lands in exactly one piece. A piece is alternating when no two neighbouring characters inside it are equal. A single character is alternating, and so is `0101`. The string `0011` and the piece `110` are not.

Each piece must be at most `frame` characters long, and no piece may be alternating. Return the fewest pieces that make a valid cut. If no valid cut exists, return `-1`.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the characters `0` and `1`
- `1 <= frame <= 10^5`
