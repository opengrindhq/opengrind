You are given two strings, `s` and `sub`, and a list `mappings` of pairs `[old, new]`. Each `old` and `new` is a single character.

A pair lets you change one character of `sub` from `old` to `new`. You may make any number of changes, including none, and use a pair as often as you like. But each position of `sub` can change at most once, so a changed character can't change again.

Return `true` if `sub`, after some choice of changes, is a substring of `s`. Otherwise return `false`. A substring is a run of neighbouring characters.

<figure data-figure="question"></figure>

## Constraints

- `1 <= sub.length <= s.length <= 5000`
- `0 <= mappings.length <= 1000`
- Each `mappings[i]` has exactly two characters, and they are different.
- `s`, `sub` and every character in `mappings` are letters or digits. Upper and lower case letters are different characters.
