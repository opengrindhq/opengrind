A circular dial has letters engraved around its edge. A fixed pointer sits at the top of the dial. At the start, the pointer is on the first letter of `ring`.

To spell a word, turn the dial one place at a time, clockwise or anticlockwise, until the letter you need is under the pointer, then press the button in the centre. Each turn of one place costs one step, and each press costs one step. The dial is circular, so the first and last letters are neighbours.

Given `ring` and a word `key`, return the fewest steps needed to spell all of `key`, in order. Each letter of `key` must be spelled by turning to it and then pressing.

## Constraints

- `ring` has between 1 and 100 letters.
- `key` has between 1 and 100 letters.
- Every letter in `ring` and `key` is a lowercase English letter.
- Every letter of `key` appears somewhere on `ring`.
