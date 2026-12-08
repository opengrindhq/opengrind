## Pattern

Read a digit string as a run of numbers, where each number follows from the last, and count the ways the rest can finish.

## Key insight

Once you know where a piece ends and how long it is, you know its value. So the end position and the length are enough to describe everything read so far.

## Questions that lead there

1. How many lengths can the first piece have?
2. If nothing is left out, what must the next piece be? What if one value is left out?
3. Once a piece is placed, the next piece has only two possible values. Does the rest of the string care how you got there?
4. So what does one position and one length need to remember?
5. How many such states are there for the whole string?

## Traps

- **Taking only one-digit first pieces.** Ask what happens when the string starts with two digits. Let them run `two-digit-start`.
- **Allowing a leading zero.** Ask whether a piece like 03 is a number anyone would write. Let them run `leading-zero-trap`.
- **Calling any jump the left-out value.** Ask how many values a jump of three leaves out. Let them run `two-missing-trap`.

## Prerequisites

- Reading a string piece by piece, with and without a fixed width.
- Memoizing or tabling a count over a small set of states.
