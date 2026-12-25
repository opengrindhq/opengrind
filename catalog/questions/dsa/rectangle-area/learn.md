## Pattern

Inclusion-exclusion: add the two sizes, then correct for the part that was added twice.

## Key insight

The part both rectangles cover is itself a rectangle. It runs from the later start to the earlier end, across and up. If an end comes before its start, that side is a gap, and it counts as zero.

## Questions that lead there

1. Show `question`. What is the area of each rectangle? Is the answer their sum?
2. How could you get the answer by counting? Show `unit-squares`, then step through it.
3. How many squares is that when the coordinates go from -10,000 to 10,000?
4. Which squares does the plain sum of the two areas get wrong, and by how much?
5. What shape is the grey part? Show `shared-part`, and step until the two areas are added.
6. Going from left to right, when are you first inside both rectangles? When do you leave one? Step to the width, then ask the same going up.
7. What if the two never meet? Show `empty-block`, and ask what a negative width is telling you.
8. At its last step, why did the code take 3 away? What should each side have been?
9. Can the rectangles be apart while the width is still positive? Show `one-gap`, then step through it.

## Traps

- **Clipping only the width.** Ask what the height comes out as when one rectangle sits above the other. Let them run `vertical-gap-trap`.
- **Clipping nothing.** Ask what two negative sides multiply to. Let them run `diagonal-gap-trap`.
- **Using the outer edges.** Taking the smaller left and the larger right edge measures the box around both. Let them run `corner-overlap`.
- **Dropping the minus sign instead of clipping.** A gap 3 wide is not a shared part 3 wide. Let them run `horizontal-apart`.

## Prerequisites

- The area of a rectangle from two opposite corners.
- Where two stretches of a line overlap: the larger start and the smaller end.
