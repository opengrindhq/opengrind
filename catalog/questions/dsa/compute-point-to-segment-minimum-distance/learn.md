## Pattern

Find the nearest spot on an endless line first, then ask whether the segment reaches it.

## Key insight

The nearest spot on the line through A and B is where a drop from P meets it at a square corner. If that spot is off the segment, the end nearer to it is the answer.

## Questions that lead there

1. Show `question`. Which spot on the segment looks nearest to P? Is it an end?
2. Walk from A to B. What happens to the gap to P on the way?
3. If you measure two spots, what does the farther one rule out? Show `thirds`, then step through it.
4. How many rounds would you need? Could you find the spot directly?
5. Forget that the line stops at A and B. Where is its nearest spot to P? Show `foot`, then step through it.
6. Why is every other spot on the line farther than the foot?
7. How can you tell, with numbers alone, how far along AB the foot is? Show `how-far`, then step through it.
8. What does it mean when that sum is negative? And when it is more than the squared length of AB?
9. Which spot is nearest then, and why? Show `past-the-ends`, then step through it.
10. The foot is on the segment. How long is the drop, without finding the foot? Show `slanted-box`, then step through it.
11. What do all these sums give when A and B are the same point?

## Traps

- **Checking only the two ends.** Ask whether a spot in the middle could be nearer. Let them run `perpendicular-trap`.
- **Measuring to the endless line.** Ask whether the foot is part of the segment. Let them run `past-b-end`.
- **Dividing by zero.** Ask how long AB is when A and B are the same point. Let them run `example-3`.
- **Dropping straight down.** The spot below P is nearest only when the segment is flat. Let them run `diagonal-inside`.
- **Adding in the cross product.** The two products are subtracted. Let them run `slanted-inside`.
- **Dividing integers for the fraction.** In C++ and Java, `along / length_sq` on integers drops to 0. Let them run `example-1`.

## Prerequisites

- The distance between two points, from the Pythagorean theorem.
- Moves right and up between two points, with signs.
- The area of a slanted box is side times height.
