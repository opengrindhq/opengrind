A typewriter has the lowercase letters `a` to `z` in a circle. Going clockwise, `b` comes after `a`, and so on up to `z`. After `z` comes `a` again. A pointer shows the current letter. It starts on `a`.

<figure data-figure="question"></figure>

Each second, you do one of these:

- Move the pointer one letter, clockwise or counterclockwise.
- Type the letter the pointer is on.

Given `word`, return the fewest seconds needed to type all its letters, in order. Letters in `word` may repeat.

## Constraints

- `1 <= word.length <= 100`
- `word` has only lowercase English letters.
