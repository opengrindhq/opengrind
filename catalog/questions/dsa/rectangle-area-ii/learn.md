## Pattern

A sweep line: move across the plane, stop only where a rectangle starts or ends, and measure the strip between two stops. Inside each strip, merge intervals.

## Key insight

Between two neighbouring edges, a rectangle crosses the whole strip or none of it. So the strip's covered area is its width times its covered height, and only the height takes work.

## Questions that lead there

1. Show `question`. Is the answer the sum of the three areas? What goes wrong?
2. How would you count it with no cleverness at all? How many unit squares could there be?
3. Show `cuts`, only the rectangles. Moving from left to right, where does the picture change? Then show the cuts.
4. Pick one strip. Can a rectangle cover only half of its width? Now show the strip.
5. So which two numbers do you need for a strip? Show `strips`, then step through it.
6. What did the strip with no rectangle add?
7. How would you get the covered height? If they say "add the heights", show `double` and stop at the second strip. How can 10 of height fit under a top of 8?
8. If you sort the ranges by their bottom, when does the next one join the block? When is there a gap?
9. Show `heights`, then step through it. At the gap, why can no later range come back to the old block?
10. How many strips are there for 200 rectangles, and what does each one cost?

## Traps

- **Adding the heights in a strip.** Ask whether two of the rectangles share any height. Let them run `stacked-overlap`.
- **Taking the new range's top, not the higher one.** Ask what happens when a small range lies inside the block. Let them run `nested-frames`.
- **Measuring from the lowest bottom to the highest top.** That counts the gaps too. Let them run `stepped-pair`.
- **Forgetting the last block.** No gap comes after it, so it must be added after the loop. Let them run `single-rect`.
- **Multiplying in 32 bits.** Ask how large one strip can be. In a language with fixed-size integers, let them run `copies-full`.

## Prerequisites

- The area of a rectangle from two opposite corners.
- Merging overlapping intervals after sorting them by where they start.
- Taking a remainder of a sum as you go.
