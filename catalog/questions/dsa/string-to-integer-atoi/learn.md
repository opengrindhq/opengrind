## Pattern

One pass from left to right through three stages: spaces, an optional sign, then digits. This is called parsing.

## Key insight

Once the running value passes the 32-bit range, the answer is the bound on that side, and more digits can't change it. So the value can be capped at 2^31 after each digit, and it never outgrows the machine's integers.

## Questions that lead there

1. Show `question`. Which characters come before the number, and which come after it?
2. In what order can spaces, a sign and digits come? What does each stage do with a character it doesn't know?
3. Show `collect`, then step through it. What ends the reading, and would a digit after `apples` count?
4. What should the answer be when the list of digits is empty?
5. The string can hold 200 digits. What type could hold that number?
6. You have 91 and the next digit is 2. How do you get 912 without a list?
7. The value has passed 2^31. Can any later digit bring the answer back into the range?
8. So what could you keep in place of the exact number? Show `capped`, then step through it.
9. Why is the cap 2^31, and not 2^31 - 1?

## Traps

- **Skipping spaces after the sign.** Ask: "Does a space after the sign belong to the number?" Let them run `sign-then-space`.
- **Wrapping around.** Ask what a 32-bit value holds after it reads 2147483648. Let them run `just-over-max`.
- **Reading a second sign.** Ask what may come right after a sign. Let them run `double-sign`.
- **Nothing to read.** Ask what to return when no digit is found, and whether every index stays in range. Let them run `empty-string`.
- **Capping one too low.** Ask which bound is further from zero. Let them run `exact-min`.

## Prerequisites

- Loops and indexing into a string.
- The range of a 32-bit signed integer.
