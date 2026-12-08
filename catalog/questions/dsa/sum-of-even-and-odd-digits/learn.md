## Pattern

One pass over the digits of a number, sorting each digit into one of two running totals.

## Key insight

Whether a digit is even depends only on its value. Take the digits one at a time, starting from the right, and add each one to the even or the odd total. You never need to know where a digit sits.

## Questions that lead there

1. How can you get the last digit of a number using arithmetic?
2. How do you get rid of that digit so the next one becomes last?
3. How do you tell from the digit itself whether it is even?
4. When does the loop have to stop, and what happens to a number with one digit?
5. Does the position of a digit change which total it goes into?

## Traps

- **Stopping one digit early.** Ask: what does your loop do when what is left of the number is exactly 10? Let them run `round-ten`.
- **Placing instead of valuing.** Ask: does a digit's place decide its parity? Let them run `position-trap`.
- **Zero digits.** Ask: does a zero digit change either total? Let them run `zeros-run`.

## Prerequisites

- Integer division and remainders.
- A simple loop that updates running totals.
