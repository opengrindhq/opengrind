## Pattern

Work a formula out as written: one loop for the outputs, and inside it one loop for the terms of the sum.

## Key insight

The complex factor only turns a sample about zero. For output k, sample n ends up k × n parts of the circle clockwise, so one cosine and one sine give its real and imaginary shares.

## Questions that lead there

1. Show `question`. How many numbers do you return for four samples, and why twice as many?
2. What is X[0]? What does the factor do to each sample when k is 0?
3. Put a complex number on a plane. What does multiplying by e^(-i·a) do to it? Show `one-sample`, then step through it.
4. With several samples that are not zero, how do you get one output? Show `turn-and-add`, then step through it.
5. Making the turns one after another, how many turns is that for 1,000 samples?
6. Sample 3 makes three turns of k parts. Where could it have gone at once?
7. Show `straight-there`, then step through it. Which directions go into the real total, and which into the imaginary one?
8. What if a sample ends up between two axes, as it can with five samples? What share does each total get?
9. What happens if the minus sign is left out? Show `wrong-way`, then step through it.

## Traps

- **Turning the wrong way.** A positive angle gives every imaginary part the wrong sign. Ask which way sample 1 turns for k = 1, then let them run `impulse-at-one`.
- **Keeping only the real part.** Samples that point up or down would be lost. Let them run `example-1`, where X[1] has both parts.
- **Updating the real part too early.** In the step-by-step version, the new imaginary part needs the old real part. Let them run `impulse-at-one`.

## Prerequisites

- Cosine and sine of an angle in radians.
- A complex number as a point with a real and an imaginary part.
- A loop inside a loop, and its cost.
