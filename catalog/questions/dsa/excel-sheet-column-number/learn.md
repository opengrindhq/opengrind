## Pattern

Reading digits left to right, where each step shifts the total one place and adds a new digit.

## Key insight

There is no zero letter. A is 1 and Z is 26, so the letters are digits from 1 to 26 in a count that moves up one place each time it passes 26. Multiply the total by 26 and add the next letter's value, and the total stays correct at every step.

## Questions that lead there

1. In the name AB, which letter is worth more, and why?
2. What does a letter in the second place count for, compared with the first place?
3. If you multiply a running total by 26, what happens to the places already counted?
4. What is the value of Z, and what would a zero letter need to be?
5. Does the order you visit the letters in matter?

## Traps

- **Adding the letters without place value.** Ask: "How much is the B worth in BB?" Let them run `double-b`.
- **Taking each letter modulo 26.** Ask: "What digit does Z get, and what should it get?" Let them run `double-z`.

## Prerequisites

- Place value in ordinary decimal numbers.
- Reading a string character by character.
