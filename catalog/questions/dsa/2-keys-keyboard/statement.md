A screen shows a single letter `A`. You have two keys, and each press is one step.

- **Copy** puts everything on the screen into the clipboard, replacing what it held. It can't copy only a part.
- **Paste** adds the clipboard's letters to the end of the screen. The clipboard keeps them, so you can paste again.

The clipboard starts empty, so the first useful press is a copy.

<figure data-figure="question"></figure>

Given an integer `n`, return the fewest steps that leave exactly `n` letters `A` on the screen. If `n` is 1, the answer is 0.

## Constraints

- `1 <= n <= 1000`
