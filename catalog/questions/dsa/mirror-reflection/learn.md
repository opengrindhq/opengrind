## Pattern

Unfold a bouncing path into a straight line, then use the greatest common divisor to find where the line first meets a corner.

## Key insight

Copy the room over each wall the beam meets, and the beam runs straight, climbing `q` on every trip. The first corner comes after `p / common` trips and `q / common` rooms up, where `common` is their greatest common divisor. Whether each count is odd or even names the corner.

## Questions that lead there

1. Show `question`. When `q` equals `p`, which corner does the beam reach?
2. The beam turns back at the east wall. What would it do if the room were copied, flipped, on the other side? Show `copied-rooms`.
3. How much does the straight beam climb on each trip? Step through `copied-rooms`.
4. How can you tell from the height alone that the beam is on a corner?
5. After an odd number of trips, which wall is the beam on? After an even number?
6. What does an odd or even number of rooms up say? Can both counts be even at the first corner?
7. How many trips can the walk take at most?
8. For a room of 6 and a climb of 4, what is the largest piece that measures both? Show `shared-factor`, then step through it.
9. In pieces of that size, how high is a room, and how much does a trip climb? So after how many trips do they first line up?

## Traps

- **Reading odd and even before dividing.** Ask how many trips the beam really makes when both sizes are even. Let them run `reduced-trap`.
- **Forgetting receptor 0.** Ask which corner goes with odd trips and even rooms up. Let them run `zero-receptor`.
- **Swapping the two counts.** Ask which count says east or west, and which says north or south. Let them run `example-1`.

## Prerequisites

- Flipping a shape over a line.
- Remainders, and what it means for one number to be a multiple of another.
- The greatest common divisor, and Euclid's algorithm for finding it.
