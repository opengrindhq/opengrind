## Pattern

Checking one property of a number, where a clever observation turns a loop into a single test.

## Key insight

A power of two has exactly one digit set in base two. Subtracting one from it flips that digit and sets every digit below, so the number and one less than it share no set digits.

## Questions that lead there

1. What do 1, 2, 4, 8 and 16 have in common? What do 3, 6 and 12 lack?
2. If you keep halving an even number, what must be left at the end for it to be a power of two?
3. Write 8 and 8 minus one in base two. What happens to the lone digit?
4. After that subtraction, which digits do the number and the result share?
5. What does that tell you about the AND of the two?

## Traps

- **Forgetting zero and negative numbers.** Ask what happens to zero when you keep halving it. Let them run `zero-input`.
- **Counting ones and ignoring the sign.** Ask what a minus sign does to the digits. Let them run `minus-eight`.
- **Only checking even numbers.** Ask whether six is a power of two. Let them run `six`.
- **Stopping the list of powers too soon.** Ask what the largest allowed value is. Let them run `two-to-the-thirtieth`.

## Prerequisites

- Base-two digits and what a bit is.
- Bitwise AND and subtraction on integers.
- Simple loops over integers.
