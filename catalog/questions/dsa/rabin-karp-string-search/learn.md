## Pattern

A rolling hash: one number stands for a window of fixed length, and it is updated as the window slides.

## Key insight

When the window moves one place, one letter leaves and one arrives, so its number is updated in constant time. A different number rules a window out for certain. An equal number is only a reason to compare the letters.

## Questions that lead there

1. Show `question`. How many starts are there to try?
2. How would you check one start? Show `every-window`, then step through it.
3. Look down one column of its grid. How many times was the same text letter compared?
4. What is quick to compare, however long the strings are?
5. How could you turn a string into one number, so that the order of the letters matters? Show `one-number`, then step through it.
6. Take the decimal numbers 1234 and 2345. How do you get the second from the first without reading all its digits?
7. Now do the same with letters. How much is the first letter of a window worth? Show `slide-number`, then step through it.
8. If two numbers differ, what does that prove about the strings?
9. If two numbers are equal, what does that prove? Show `same-number`, then step through it.
10. Which text makes even this search compare many letters?

## Traps

- **Stopping one place early.** Ask where the last window starts. Let them run `end-match-trap`.
- **Trusting the number.** Ask whether equal numbers prove equal strings. With base 256, let them run `hash-collision-trap` if their modulus is 101, or `large-modulus-trap` if it is 1,000,000,007.
- **Taking out the bare code.** The leaving letter is worth its code times the base to the power `m - 1`, not its code alone. Let them run `digits`.
- **A number below zero.** In C++, Java and JavaScript, `%` keeps the minus sign. Ask what happens when the leaving letter's part is larger than the window's remainder. Let them run `mixed-case` with the modulus 1,000,000,007.
- **Jumping past a match.** Ask whether the next match can start inside this one. Let them run `overlap-run`.

## Prerequisites

- Comparing a substring with a string, letter by letter.
- Character codes.
- Remainders, and that adding and multiplying work on them.
