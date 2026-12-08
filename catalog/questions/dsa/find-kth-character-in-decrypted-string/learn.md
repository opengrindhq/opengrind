## Pattern

Scan a run-length style string once, adding up how many characters each piece produces, until the piece holding position K is found.

## Key insight

A piece is a block that repeats. If you know how many characters came before it, position K is inside it exactly when K is more than that count and at most that count plus the block's length. Inside the block the letters repeat, so only the position modulo the letter count matters.

## Questions that lead there

1. How long is the decrypted string if the whole encrypted string is one piece?
2. Where does the second piece start in the decrypted string?
3. Given where a piece starts, how do you tell whether K is inside it?
4. If K is inside, does the answer depend on the whole piece, or only on one part of it?
5. How would you get that part from K and the start of the piece?

## Traps

- **Reading the count as one digit.** Ask: "How many digits can one count have?" Let them run `two-digit-count`.
- **Forgetting where the piece starts.** Ask: "Where does this piece start in the decrypted string?" Let them run `block-offset-trap`.
- **Treating a repeated letter as a special case.** Ask: "Can the same letters appear in two pieces in a row?" Let them run `split-pieces`.

## Prerequisites

- Reading a string by index and parsing digits.
- Modulo arithmetic on positions.
