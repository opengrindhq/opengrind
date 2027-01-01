## Pattern

Turn a picture into one length with two limits, then compare squares so that no root is needed.

## Key insight

Two outlines meet exactly when the distance between the centers is at least `|r1 - r2|` and at most `r1 + r2`. Lengths are never negative, so comparing their squares gives the same answer in whole numbers.

## Questions that lead there

1. Show `question`. Which of these two pairs share a point, and how can you tell?
2. Keep both radii fixed and move the second circle away. What one length is changing?
3. How far apart can the centers be before the circles lose contact?
4. Now bring the centers close together. Can the outlines lose contact again?
5. How far out must the small circle move before it reaches the big one's outline?
6. Show `distances`, then step through it. Which cases land outside the stretch, and why?
7. The distance needs a square root. What could go wrong with a decimal root when the values are near a billion?
8. Do you need the distance itself, or only which side of a limit it is on?
9. What happens to the order of two lengths when you square both? Show `squares`, then step through it.
10. How large can the squares get, and what type holds them?

## Traps

- **Checking only the far limit.** Ask: "What if one circle is tiny and sits near the big one's center?" Let them run `nested-trap`.
- **Leaving out circles that touch.** Ask what the distance is at the exact moment of contact. Let them run `example-1`.
- **Taking a decimal root.** Ask how many digits the number under the root has. Let them run `one-past-touch`.
- **Squaring in 32 bits.** Ask how far apart the centers can be in one direction, then square it. Let them run `big-touch` in C++ or Java.

## Prerequisites

- The distance between two points, from the differences of their coordinates.
- Knowing that 32-bit integers overflow, and how to use a 64-bit one.
