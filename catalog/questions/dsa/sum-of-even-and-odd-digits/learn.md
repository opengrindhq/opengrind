## Pattern

Reading the digits of a number one at a time from the right, and adding each one to the sum that fits its value.

## Key insight

Whether a digit is even depends only on its own value. So each digit can be handled alone: read the last digit, add it to the even sum or the odd sum, take it off, and go on until `n` is 0.

## Questions that lead there

1. Show `question`. Which of these digits are even, and which are odd?
2. How would you do it with the number as text? How many digits do you read, and what do you store?
3. Without text, how can you get the last digit of a number? How do you take it off?
4. Once you have a digit, how do you choose its sum? Show `one-by-one`, then step through it.
5. How do you know that no digit was skipped or added twice when the loop stops?
6. What happens when the digit is 0 but more digits are left? Show `zero-goes-on`, then step through it.
7. What if the loop runs only while `n` is greater than 10? Show `ten-left`, then step through it.
8. Does the place of a digit change which sum it joins? Show `value-not-place`, then step through it.
9. How many passes does the loop make for one billion?

## Traps

- **Stopping one digit early.** Ask: "What does your loop do when exactly 10 is left?" Let them run `round-ten`, where the whole 10 joins the even sum.
- **Going by the place of a digit.** Ask: "Does the place of a digit decide whether it is even?" Let them run `position-trap`, where every digit is odd.
- **Stopping at a zero digit.** Ask: "Your digit is 0. Is n 0 too?" Let them run `example-2`, where the zeros are in the middle.

## Prerequisites

- Remainders, and division that drops the fraction.
- A loop that keeps a running sum.
