Alice types a word on a keyboard with only two keys.

- **Key 1** adds the letter `a` to the end of the text on the screen.
- **Key 2** changes the last letter on the screen to the next letter of the alphabet: `a` becomes `b`, `b` becomes `c`, and so on. `z` becomes `a`.

The screen starts empty, so the first press has to be Key 1.

<figure data-figure="question"></figure>

Alice wants the screen to show `target`, and she uses as few presses as possible.

Return a list of the text on the screen after each press, from the first press to the last.

## Constraints

- `1 <= target.length <= 400`
- `target` contains only lowercase English letters.
