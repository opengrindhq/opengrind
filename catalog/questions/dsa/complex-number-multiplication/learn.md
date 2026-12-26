## Pattern

Read integers out of a text, work on the integers, and write the result back in the same form.

## Key insight

Each piece of one number meets each piece of the other, which gives four products. Count the i's in a product to know where it goes. With i twice, the letter disappears and the sign flips.

## Questions that lead there

1. Show `question`. Which two integers does each text hold, and what stands between them?
2. The second text has a plus sign and then a minus sign. Which of them belongs to the integer?
3. How would you cut a text whose real part has three digits? Show `cut`, then step through it.
4. Call the numbers a + bi and c + di. How many products do you get when every piece meets every piece?
5. Which products have no i, which have one, and which has two? Show `products`, and stop after the fourth box.
6. The statement says what i times i equals. What does that do to the last box? Go on to the next step.
7. Which boxes make the imaginary part, and why can't they join the real part?
8. How do you know that no product was missed or used twice?
9. What goes wrong if the last box is added as it stands? Show `sign-slip`.
10. What if the code always takes one character for the real part? Show `one-digit`, and look for the digit nobody reads.
11. How do you write the answer when the imaginary part is negative?

## Traps

- **Adding the box with i twice.** Ask: "What is i times i, and what does that do to this product?" Let them run `sign-trap`.
- **Reading one character for the real part.** Ask: "Where does the real part end when it has two digits?" Let them run `one-digit-trap`.
- **Dropping the plus sign before a minus sign.** Ask what form the answer must have. Let them run `example-1`.

## Prerequisites

- Multiplying two sums in brackets, piece by piece.
- Cutting a text at a character and reading an integer from it.
