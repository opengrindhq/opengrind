## Pattern

One pass from left to right through three stages: spaces, an optional sign, then digits.

## Key insight

The digits can spell a number far past the 32-bit range, so the running value must stay small. Once it passes the limit the final answer is already decided, so the rest of the digits cannot change it. Capping the value at each step keeps it safe and gives the same result.

## Questions that lead there

1. Which characters may come first, and which of them must you skip?
2. Does a sign change the digits you read, or only the final answer?
3. What should the answer be when the sign is followed by a space?
4. What does a 32-bit register hold after it reads 2147483648?
5. Once the value is past the limit, do later digits still matter?

## Traps

- **Skipping spaces after the sign.** Ask: "Does a space after the sign belong to the number?" Let them run `sign-then-space`.
- **Wrapping around.** Ask what happens to the running value when it is too large for 32 bits. Let them run `just-over-max`.
- **Reading past a second sign.** Ask what a second sign means in front of digits. Let them run `double-sign`.
- **Nothing to read.** Ask what to return when no digit is found. Let them run `empty-string`.

## Prerequisites

- Loops and indexing into a string.
- The range of a 32-bit signed integer.
