Two strings, `s` and `sub`, are the input, together with a list `mappings` of pairs `[old, new]`. Each `old` and `new` is a single character.

A pair permits changing one character of `sub` from `old` into `new`. Any number of changes may be made, yet each position of `sub` may be changed at most once, so a character that has already changed cannot change again.

Return `true` if, after some of these changes, `sub` is a substring of `s`, and `false` otherwise. A substring is a contiguous, non-empty part of a string.

## Constraints

- `1 <= sub.length <= s.length <= 5000`
- `0 <= mappings.length <= 1000`
- Each `mappings[i]` has exactly two characters, and they are different.
- `s`, `sub`, and every character in `mappings` are letters or digits.
