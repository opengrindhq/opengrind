## Pattern

One pass over the characters, judging each character on its own.

## Key insight

Whether a string is binary depends only on its characters, one at a time. Once one character fails, the answer is settled, so there is no need to keep looking.

## Questions that lead there

1. What characters are allowed in a binary string?
2. Does the position of a character change whether it is allowed?
3. If a character is not allowed, can any later character fix the answer?
4. So how much of the string must you read before you know the answer?

## Traps

- **Leading zeros.** A string that starts with a zero is still binary. Ask whether the statement forbids it. Let them run `leading-zeros`.
- **Any good character.** Finding a zero or a one does not settle it. Let them run `digit-two-mid`.
- **Whitespace.** A space is not a zero or a one. Let them run `trailing-space`.

## Prerequisites

- Loops over the characters of a string.
- Comparing a single character with a value.
