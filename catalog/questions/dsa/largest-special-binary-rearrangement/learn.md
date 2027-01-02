## Pattern

Divide and conquer on a nested string: cut it into pieces, solve each inside the same way, then sort the pieces.

## Key insight

Swaps can put neighbouring pieces in any order, and a piece's inside is a smaller good string of its own. So make every inside as large as possible first, then put the pieces from largest to smallest.

## Questions that lead there

1. Show `question`. Why are the blue piece and the pink piece both good? What does one swap give?
2. How would you find the answer with no cleverness at all? Show `every-swap`, then step through it.
3. Why does the number of strings get out of hand when there are many different pieces?
4. Draw the string as a line, up for a 1 and down for a 0. Where can one piece end? Show `cuts`, then step through it.
5. If two neighbours can always swap, which orders of the pieces can we reach? Which one do we want?
6. Take the first and last character off a piece. What kind of string is left?
7. Should we order the pieces before or after we improve their insides? Try `11011000` and `111000`.
8. Show `inside-first`, then step through it. Ask what each string is waiting for.
9. How do we know the piece that wins the comparison should go first, even when the lengths differ?

## Traps

- **Leaving the insides alone.** The string may be one single piece, so ordering the outside changes nothing. Let them run `nested-trap`.
- **Sorting before the insides are finished.** An inside that improves can change which piece is larger. Let them run `inside-first-trap`.
- **Putting the longest piece first.** The first place two pieces differ decides, not the length. Let them run `longer-not-larger-trap`.
- **Cutting at every 0.** A piece ends only when its 1s and 0s are equal in number. Ask them to cut `1100` by hand.

## Prerequisites

- Functions that call themselves.
- Keeping a running count while reading a string.
- How two strings are compared, place by place.
