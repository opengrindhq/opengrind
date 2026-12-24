## Pattern

Binary search on the answer: try a length, count the pieces it gives, and rule out every length on one side of it.

## Key insight

A longer piece never gives more pieces. So the lengths split once, into enough and too few, and one count in the middle settles a whole side.

## Questions that lead there

1. Show `question`. How many pieces of length 6 does the ribbon of 13 give? What about the ribbon of 4?
2. How do you count the pieces over all the ribbons? Show `one-length`, one stage at a time.
3. With no cleverness at all, how would you find the longest length that gives enough? Show `try-each`, then step through it.
4. How much work is that for 100,000 ribbons, each up to 100,000 long?
5. Make the piece one longer. Can any ribbon give more pieces than before?
6. So what do the counts look like across all the lengths? Show `one-block`, one stage at a time.
7. You try one length and it gives enough. Which lengths are settled? What if it gives too few?
8. What is the longest length worth trying? Where should the low end start, if maybe no length works?
9. Which length should you try first? Show `halve-lengths`, then step through it.
10. When mid gives enough, why does lo move onto mid and not past it?
11. What if even length 1 gives too few? Show `none-works`, then step through it.

## Traps

- **Counting ribbons, not pieces.** Ask whether one long ribbon can give more than one piece. Let them run `equal-ribbons`.
- **Sharing the total length evenly.** Dividing the summed length by k joins leftovers from different ribbons. Ask whether two leftovers can make one piece. Let them run `one-big-many-small`.
- **Returning one when nothing works.** Ask which length was tested when the search ended. Let them run `one-piece-short`.
- **Rounding mid down.** Ask what mid is when only two lengths are left, and whether the range shrinks. Let them run `example-2`, where the loop never ends.
- **Moving lo past a mid that works.** Ask what happens if mid was the answer. Let them run `example-3`.

## Prerequisites

- Integer division, which rounds down.
- Binary search on a sorted list.
