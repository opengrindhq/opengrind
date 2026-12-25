## Pattern

One pass over the digits with a running total, where one remembered sign gives the next.

## Key insight

Two digits side by side always have opposite signs. So start with a plus and flip the sign for each next digit: no place has to be counted.

## Questions that lead there

1. Show `question`. What sign does each of these digits get, and what is the total?
2. How could you work out the sign of one digit without looking at any other sign?
3. If you count the digits before each digit, how many do you count for a number of ten digits?
4. You know the sign of one digit. What does that tell you about the next one?
5. So what do you need to remember from one digit to the next? Show `one-pass`, then step through it.
6. What sign does the last digit get when the count of digits is odd? Show `odd-count`, then step through it.
7. Can you skip a digit that is 0? Show `zeros-count-too`, then step through it.
8. What would happen if you started with the last digit? Show `signs-from-the-right`, then step through it.
9. Is this faster in a way you would notice? What else do you gain?

## Traps

- **Starting on the right.** Ask: "What sign does the first digit get in a four-digit number?" Let them run `even-length-trap`.
- **Taking away every digit after the first.** Ask: "What sign does the last digit get in a three-digit number?" Let them run `subtract-rest-trap`.
- **Skipping a 0.** Ask: "Which sign does the digit after the 0 get?" Let them run `zero-digits`.

## Prerequisites

- Reading the digits of a number from left to right.
- Keeping a running total in a loop.
