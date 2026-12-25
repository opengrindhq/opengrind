## Pattern

Count one kind of thing in a single pass, then see which allowed shapes that count fits.

## Key insight

The number of capitals nearly decides the answer. None fits, all fits, and anything from two up to one short of all never fits. Only a lone capital needs a second look: it must be the first letter.

## Questions that lead there

1. Show `question`. What are the three shapes, and which one does this word have?
2. In a word of five letters, how many capitals could there be?
3. Which of those numbers fit a shape, and which can never fit?
4. Show `no-shape`. The first letter is lower case. Which number does that rule out?
5. The next letter is a capital. Which number goes now? Step through to the end.
6. Four is left. Why does it fit no shape?
7. Show `front-capital`, then step through it. One is left. Is that enough to say yes?
8. Show `inside-capital`, then step through it. It ends on the same number. What makes the answer different?
9. Show `every-capital`. What should the count be compared with, so that it works for a word of any length?
10. What happens to a word of one letter?

## Traps

- **Accepting a lone capital anywhere.** Ask: "Where may the one capital sit?" Let them run `lone-capital-inside`.
- **Insisting on a capital first letter.** Ask whether a word with no capitals is allowed. Let them run `all-lower-word`.
- **Checking only the first letter.** Ask what the letters after a capital may be. Let them run `two-caps-then-lower`.
- **Checking only the first two letters.** Ask whether a later letter can still break the shape. Let them run `capital-both-ends`.

## Prerequisites

- Reading a string one letter at a time.
- Telling a capital letter from a lower-case one in code.
- Keeping a count in a loop.
