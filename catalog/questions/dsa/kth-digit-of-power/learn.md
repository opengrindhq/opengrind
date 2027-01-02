## Pattern

Reading one digit of a number with integer division: drop the digits to its right, then keep the units digit.

## Key insight

Exactly `k - 1` digits stand to the right of place `k`. Dividing by a 1 with that many zeros drops them, and the digit we want becomes the units digit.

## Questions that lead there

1. Show `question`. What is 5 to the power 3, and which digit is at place 2?
2. From which end does `k` count?
3. Could you write the number as text and read one character? Which character would it be?
4. Now without text. How do you get only the units digit of 1024?
5. What is 1024 divided by 10, without the fraction? And divided by 100? What happened to the digits?
6. How many digits stand to the right of place `k`? What should you divide by to drop them all? Show `drop-digits`, then step through it.
7. Why can the dropped digits never change the ones we keep?
8. What should happen for `k = 1`, and when `k` is the number of digits? Show `every-place`, then step through it.
9. How large can the power get, and which integer type holds it?

## Traps

- **Counting from the left.** Ask: "Which end does k count from?" Let them run `from-left-trap`, then show the picture from-the-left, which is that run. The first example does not catch it, because the 2 is in the middle of 125.
- **Dropping one digit too many.** Dividing by a 1 with k zeros loses the digit we want. Let them run `example-1`: it gives 1, not 2.
- **Starting the product at n.** When m is 0 nothing is multiplied, so it gives n, not 1. Let them run `zero-power`.
- **A 32-bit integer.** The power can have 18 digits. Let them run `max-leading`.
- **Floating point numbers.** They hold about 16 digits, so the digits at the right end of a large power are wrong. Let them run `max-units`.

## Prerequisites

- Integer division, and what is left over after it.
- Place value: units, tens, hundreds.
- Raising a number to a power by repeated multiplication.
