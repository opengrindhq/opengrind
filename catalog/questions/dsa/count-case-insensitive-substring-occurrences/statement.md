Given two strings, `parent` and `sub`, return how many times `sub` occurs in `parent`. Ignore letter case: `A` and `a` match each other. Digits and spaces match only themselves.

Occurrences may overlap, and each one counts. For example, `aa` occurs twice in `aaa`, at positions 0 and 1.

<figure data-figure="question"></figure>

If `sub` doesn't occur, or is longer than `parent`, return 0.

## Constraints

- `1 <= parent.length <= 10^5`
- `1 <= sub.length <= 100`
- `parent` and `sub` contain only English letters, digits and spaces.
