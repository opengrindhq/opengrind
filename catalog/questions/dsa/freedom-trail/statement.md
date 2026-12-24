A round dial has letters engraved on its edge. A fixed pointer sits at the top. The string `ring` lists the letters clockwise, and at the start `ring[0]` is under the pointer. The dial is a circle, so the last letter is next to the first. A letter may appear more than once.

You spell the word `key` one letter at a time, in order. For each letter:

- Turn the dial until that letter is under the pointer. You may turn it clockwise or anticlockwise. Each place you turn costs one step.
- Press the button in the centre. A press costs one step, even when the letter was already under the pointer.

Return the fewest steps needed to spell all of `key`.

<figure data-figure="question"></figure>

## Constraints

- `ring` has between 1 and 100 letters.
- `key` has between 1 and 100 letters.
- Both hold only lowercase English letters.
- Every letter of `key` appears on `ring`.
