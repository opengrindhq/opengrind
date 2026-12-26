## Pattern

One pass over a string, where each digit is worked out with the letter just before it.

## Key insight

A digit needs only the letter before it. We write only where digits were, so that letter is always the one from the string given. One pass is enough, and each new letter goes straight over its digit.

## Questions that lead there

1. Show `question`. What does the 5 become, and which letter did you count from?
2. The 1 in `a1` and the 1 in `y1` are the same digit. Do they become the same letter?
3. You could build a new string after each digit. How many characters would that copy for 100 characters?
4. Show `one-pair` and step through it. For one digit, which other character do we read?
5. How far does `i` move to reach the next digit?
6. Could a letter we wrote ever be read by a later digit? Show `only-letters`, then step through it and see where each arrow starts.
7. The last letter there has no digit after it. What should happen to it?
8. In code, how do you get from `q` to the letter five places on without counting?

## Traps

- **Replacing every copy of a digit.** Ask: "If the same digit follows two different letters, can one letter be right for both?" Let them run `same-digit-trap`, then show the picture of it going wrong, every-copy.
- **Adding the digit's character instead of its value.** Ask: "What number is stored for the character 0?" Let them run `zero-shift`.
- **Expecting a digit after every letter.** Ask: "What comes after the last letter?" Let them run `single-letter`.

## Prerequisites

- Reading a string by index.
- Turning a digit character into a number, and a number into a letter.
