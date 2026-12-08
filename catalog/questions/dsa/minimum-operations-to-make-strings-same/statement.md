You are given two strings, `initial` and `target`, of the same length. Each string holds the letters `a` and `b` and exactly one empty slot, written `_`.

One move changes the string in one of two ways:

- Swap the empty slot with an adjacent character.
- Jump the empty slot over the character next to it, landing two places away. A jump is allowed only when the character being jumped over differs from the character at the landing place.

Return the fewest moves needed to turn `initial` into `target`, or `-1` if that can't be done.

## Constraints

- `1 <= length of initial = length of target <= 12`
- Each string contains exactly one `_`, and every other character is `a` or `b`.
