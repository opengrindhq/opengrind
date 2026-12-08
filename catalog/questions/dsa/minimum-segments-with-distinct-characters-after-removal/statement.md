Given a string `s` of lowercase letters, pick exactly one letter from `a` to `z` and delete every copy of it from `s`. Keep the other letters in their original order, so the pieces on either side of a deleted letter join up.

Call the string that is left `t`. Split `t` into the fewest non-empty contiguous segments such that no segment contains the same letter twice. If `t` is empty, it needs zero segments.

Return the fewest segments you can get by choosing the letter well. Deleting a letter that does not appear in `s` removes nothing.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters.
