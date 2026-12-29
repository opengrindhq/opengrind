## Pattern

One box per length of the string's front, each filled from shorter ones, with the Z-function answering every comparison in advance.

## Key insight

Moves only add letters at the end, so every string on the way is the front of the target. The last move into a length is an append from one letter less, or a doubling from half the length when the two halves are equal.

## Questions that lead there

1. Show `question`. What do the two moves do to the string?
2. After any move, what can the current string be, if we still want to end on the target?
3. So how many different strings can we ever stand on?
4. Which moves could be the last one into a given length?
5. When can a doubling be the last move?
6. Show `last-move`, then step through it. Why are the boxes it looks back at already final?
7. Would it be simpler to double the moment it fits? Try six equal letters, then show `too-early`.
8. How many letters do all those comparisons read when every letter is the same?
9. What one number per position would answer every comparison?
10. Say the letters from position 3 match the front for three letters. What do you know about position 4 without reading it? Show `matches`, then step through it.
11. What if the twin's match is longer than what is left of the box? Show `box-end` and stop at position 2.
12. For an even length, which match length do you look at, and how large must it be? Show `one-look`, then step through it.

## Traps

- **Doubling the moment it fits.** Ask: "Which length do you want to stand on just before the last move?" Let them run `early-double-trap`, where it takes five moves instead of four.
- **Checking only the first letter of each half.** Ask whether one letter proves the rest. Let them run `first-letter-trap`, where it returns 3 instead of 4.
- **Doubling into an odd length.** Rounding the half down compares two pieces that leave a letter over. Let them run `five-same`, where it returns 3 instead of 4.
- **Copying a match length past the end of the box.** Ask: "How many letters of the box are left?" Let them run `copy-past-box-trap`, where the answer comes out one too low.
- **Counting a move for the empty string.** The first box is 0. Let them run `example-3`, where starting at 1 gives 2.
- **Reading both halves every time.** It is right but slow. Ask how many letters it reads on `single-letter-max`.

## Prerequisites

- Reading a string by position, and what a prefix is.
- Filling a list where each entry is worked out from earlier ones.
- Big-O for a loop inside a loop.
