You are given a string `s` of `n` lowercase letters. A window is a run of neighbouring positions in `s`. It starts as the whole string.

Repeat these two moves until the window is empty:
- Pick any position `i` in the window, and add `s[i]` to the end of your answer.
- Keep one side: either only the positions left of `i`, or only the positions right of `i`. That side, which may be empty, is the new window.

Return the largest answer you can build. Compare answers in dictionary order, so `b` is larger than `az`, and `ba` is larger than `b`.

<figure data-figure="question"></figure>

## Constraints
- `1 <= n <= 100`
- `s` contains only the letters `a` to `z`
