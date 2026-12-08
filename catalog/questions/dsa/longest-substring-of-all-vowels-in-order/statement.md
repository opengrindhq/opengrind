A substring is beautiful when it holds all five vowels, `a`, `e`, `i`, `o` and `u`, and its letters are in alphabetical order. Repeats are allowed, so `aeeiioouu` is beautiful, while `uaeio` is not (its letters are out of order) and `aeiu` is not (it has no `o`).

Given a string `word` made only of those five letters, return the length of its longest beautiful substring. If no substring is beautiful, return 0. A substring is a run of letters that sit next to each other in `word`.

## Constraints

- `1 <= word.length <= 5 * 10^5`
- `word` holds only the letters `a`, `e`, `i`, `o` and `u`
