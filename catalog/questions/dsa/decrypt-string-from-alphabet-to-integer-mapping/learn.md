## Pattern

A left-to-right scan where the size of each step depends on what the scan sees ahead.

## Key insight

A hash always closes a two-digit code. So the character two places ahead says whether the current digit starts one letter or two. Read that one character ahead, then move by one or by three.

## Questions that lead there

1. Can a single digit always be a letter? When can it not be?
2. Where does a hash sign sit, relative to the digits of the code it closes?
3. If you are at a digit, what does the character two places on tell you?
4. After you read a code, which index is the next letter at?
5. What should happen when the string ends in a single digit?

## Traps

- **Joining digits without a hash.** Ask: "Does 1123 have any hash in it? How many letters is that?" Let them run `digits-without-hash`.
- **Stepping back one place after a code.** Ask: "Which digits did you just read, and are you going to read them again?" Let them run `mixed-hash-tail`.
- **Zero by itself.** A zero never stands alone. It is only the second digit of `10#` to `20#`. Let them run `ten-code`.

## Prerequisites

- Reading a string by index.
- Converting a digit character to a number and a number to a letter.
