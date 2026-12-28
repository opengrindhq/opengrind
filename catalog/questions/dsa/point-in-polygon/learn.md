## Pattern

Ray casting: send a ray from the point and count the edges it crosses. Check first whether the point is on an edge.

## Key insight

The ray's far end is outside, and every crossing swaps the side. So an odd number of crossings means the animal is inside. The count can't be trusted when the animal is on the fence, so that is checked first.

## Questions that lead there

1. Show `question`. You can see that the animal is inside. Why isn't it enough to compare it with the leftmost and rightmost corners?
2. Is there any place you know is outside, whatever the shape? Show `in-and-out` with only the ray.
3. Walk back from the far end. What happens each time you cross the fence? Now show the sides.
4. The ray leaves the fence exactly at a corner. How many edges meet there, and how many swaps should they make?
5. Show `corner-count`. Can one rule about the ends of an edge get all three corners right?
6. An edge has one end above the ray and one not. Where does it meet the ray's height? Show `left-or-right`, one stage at a time.
7. Multiplying by a negative number does what to a less-than sign? When does that happen here?
8. Show `cast-ray`, then step through it. Before each step, ask whether this edge will be counted.
9. What if the animal stands on the fence? Show `count-only`, then step through it.
10. How do you test that a point is on an edge, and not only in line with it? Show `fence-first`.

## Traps

- **Only counting crossings.** Ask where the ray starts when the animal is on the right side of a square. Let them run `trap-right-side`.
- **Counting both edges at a corner.** Ask how many times the ray leaves the fence at corner C. Let them run `example-4`.
- **Checking only that the animal is in line with an edge.** Ask what happens one step past the edge's end. Let them run `zero-outside`.
- **Using the same comparison for edges that go down.** Ask what multiplying by a negative number does. Let them run `example-1`.
- **Counting edges on both sides of the animal.** Ask which way the ray goes. Let them run `negative-inside`.

## Prerequisites

- Coordinates, and the slope of a line between two points.
- Multiplying and comparing integers, negative ones too.
- The remainder operator, to join the last corner to the first.
