## Pattern

Read the string once, and let a few flags say what kinds of character are still allowed.

## Key insight

Each character is either fine or not, depending on what came before it. Keeping flags for "digit seen", "dot seen" and "exponent seen" is enough to decide every step. The exponent starts a fresh count, so its digits have to be checked on their own.

## Questions that lead there

1. Write down where a sign may appear. What decides whether it is allowed?
2. Which characters can appear only once in a number?
3. What is different about the part after the exponent letter?
4. What does the string need at its very end to be a number?
5. If you had to decide each character without looking back, what would you remember?

## Traps

- **A sign in the wrong place.** Only the first character or the one after the exponent letter may be a sign. Let them run `sign-after-sign`.
- **Two dots.** One dot is allowed in the number. Let them run `two-dots`.
- **A dot after the exponent.** The exponent is a whole number. Let them run `dot-after-exponent`.
- **A signed exponent.** The exponent may start with a sign. Let them run `exponent-sign`.
- **Words that a parser accepts.** A number is only digits, signs, a dot and the exponent letter. Let them run `word-inf`.

## Prerequisites

- Reading a string one character at a time.
- Flags or a small set of states, and how to reset them at a boundary.
