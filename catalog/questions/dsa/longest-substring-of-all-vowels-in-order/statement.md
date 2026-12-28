You are given a string `word` made only of the letters `a`, `e`, `i`, `o` and `u`. The picture shows one such word, with each letter's position above it.

<figure data-figure="question"></figure>

A substring is a run of letters that sit next to each other in `word`. It is beautiful when both of these hold:

- It contains all five vowels, each at least once.
- Its letters are in alphabetical order. The same letter may repeat.

So `aeeiioouu` is beautiful. `uaeio` is not, because its letters are out of order. `aeiu` is not, because it has no `o`.

Return the length of the longest beautiful substring. If there is none, return 0.

## Constraints

- `1 <= word.length <= 5 * 10^5`
- `word` holds only the letters `a`, `e`, `i`, `o` and `u`
