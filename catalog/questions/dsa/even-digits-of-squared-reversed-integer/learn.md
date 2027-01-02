## Pattern

Use numbers for arithmetic and text for reading digits, and change between the two at the right moments.

## Key insight

Text gives the digits from left to right, the order the answer needs. Reading the reversed text back as a number drops its leading zeros.

## Questions that lead there

1. Show `question`. What is 345 reversed, and what do you do with it next?
2. How can you get the last digit of a number with arithmetic alone?
3. How do you build the reversed number from those digits? Show `reversing`, then step through it.
4. What happens to the zeros at the end of 1000? Show `zeros-first`, then step through it.
5. If you take the square's digits from the end, where must each even digit go? Show `from-the-end`, then step through it.
6. What does that loop do when the square is 0?
7. Which form of the square gives its digits from left to right?
8. How do you get from `n` to the square with text? Show `text-to-number`, then step through it.
9. Which digits do you keep, and how do you join them? Show `left-to-right`, then step through it.
10. Is 0 an even digit? Show `zero-left-out`, then step through it.

## Traps

- **Leaving out 0.** Ask: "Which digits divide by 2 with nothing over?" Let them run `ninety-nine`.
- **Kept digits in the wrong order.** Ask: "Which digit of the square did you read first?" Let them run `example-1`.
- **Nothing returned for 0.** Ask: "Does a loop that runs while the number is above 0 start at all?" Let them run `just-zero`.
- **Squaring before reversing.** Ask: "Which step comes first?" Let them run `example-1`.
- **A square too large for 32 bits, in C++ or Java.** Ask: "How large can the square get?" Let them run `nines`.

## Prerequisites

- The remainder on dividing by 10, and dividing by 10 without the fraction.
- Turning a number into text, and text into a number.
