## Pattern

Pairwise geometry: cross two rectangles with max and min of their edges, and show that two at a time is enough.

## Key insight

A third rectangle can only cut a shared part down. So any square that fits in a bigger group's shared part also fits in the part two of its rectangles share, and checking every pair is enough.

## Questions that lead there

1. Show `question`. Which rectangles lie partly over each other, and which only touch?
2. Take just two rectangles. Across, from where to where are both there? Show `shared-part` up to the grey bar across.
3. Now ask the same going up. What shape is the shared part? Show the next stage.
4. The shared part is 4 wide and 2 tall. How big a square fits? Show the last stage.
5. The task allows two or more rectangles. How would you try every choice? Show `every-group`, then step through it.
6. Stop where rectangle 3 joins 1 and 2. The pink still shows what 1 and 2 share. Where is the part all three share? Could it ever have grown?
7. How many groups could 1,000 rectangles make?
8. If a third rectangle never helps, which groups are left to check? Show `every-pair`, then step through it.
9. Rectangles 0 and 2 are apart. What does the width come out as, and what should the code do with it?
10. How many pairs do 1,000 rectangles make? Is that fast enough?

## Traps

- **Squaring a gap.** Two rectangles apart both ways give a negative width and height, and the square of a negative side is positive. Let them run `stepped-apart`.
- **Picking the pair that shares the most area.** A long thin strip has a big area and a small square. Let them run `thin-overlap-trap`.
- **Using the longer side, or width times height.** Ask whether that shape fits both ways and is a square. Let them run `two-rectangles`.
- **Comparing only neighbours in the list.** The best two may be far apart in the input. Let them run `far-pair-trap`.
- **A 32-bit area.** In C++ or Java, squaring a side near 10^7 overflows. Let them run `huge-pair`.

## Prerequisites

- Two nested loops over a list.
- Coordinates on a plane, and finding the overlap of two ranges on a line.
