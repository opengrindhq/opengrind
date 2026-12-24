## Pattern

Two pointers, one in each string, moving at different speeds. One string gives the instructions and the other is checked against them.

## Key insight

A number in the abbreviation says how many letters were cut, not which. So read all its digits as one number and jump that far in the word. Only the kept letters need comparing.

## Questions that lead there

1. Show `question`. What does the first letter of `abbr` tell you about the word? What does the `8` tell you?
2. Does one character of `abbr` always stand for one letter of the word? So can a single position serve both strings?
3. When you read a letter, what do you check, and how far does each position move?
4. When you read a number, is there anything to check in the letters it covers?
5. Show `walk`, then step through it. Before each step, ask where `i` lands.
6. What if you take each digit as its own count? Show `digit-trap`, then step through it.
7. When is a zero fine, and when is it not?
8. Show `too-many`, then step through it. What must you check before you compare a letter?
9. The abbreviation is finished. What must be true of `i`?

## Traps

- **Reading each digit on its own.** Ask what 20 means for a word of twenty letters. Let them run `full-skip-twenty`.
- **Accepting a count of zero.** An empty run can't be cut. Let them run `zero-skip`.
- **Refusing only the number zero, not a zero in front.** 02 has the value two, but it isn't written correctly. Let them run `leading-zero`.
- **Comparing past the end of the word.** After a jump, the position may have no letter under it. Let them run `example-2`.
- **Checking only that the word ran out.** A jump past the end is wrong too: the position must equal the length, not just reach it. Let them run `single-too-long`.

## Prerequisites

- Reading a string by position.
- Turning a run of digits into a number.
