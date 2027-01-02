## Pattern

Binary search on a stretch of the line. We search for a place, and test whether a guess is too far left or too far right.

## Key insight

Moving right inside a gap, the push from the left only falls and the push from the right only rises. So they are equal once, and one test at any place tells us on which side of it that is.

## Questions that lead there

1. Show `question`. With only two magnets, where do the pushes balance? What changes when a third one joins?
2. Pick any place in a gap. How would you check whether the pushes balance there?
3. Just past the left magnet of a gap, which side is stronger? And just before the right magnet?
4. So what must happen somewhere in between? Show `walk`, then step through the first gap.
5. As we move right, what happens to each magnet's distance? What does that do to the two sums?
6. Can the two sums be equal twice in one gap?
7. To be within 0.001 in a gap of 10,000, how many stops could the walk need?
8. Suppose the left is stronger at the middle of the gap. Which half can we throw away, and why?
9. What do we do with the half that is left? Show `halving`, then step through it.
10. How do you decide when to stop?

## Traps

- **Returning the middle of the gap.** Ask what the magnets outside the gap do to the balance point. Let them run `trap-midpoints`.
- **Moving the wrong end.** When the left is stronger, the lower end moves up. The other way round, the range closes in on a magnet. Let them run `trap-midpoints`.
- **Too few rounds.** The rounds needed depend on how wide the gap is, not on how many magnets there are. Ten rounds fail on `two-magnets-far`.
- **Only the two nearest magnets.** Every magnet pushes on every point, however far away. Let them run `close-pair-then-far`.

## Prerequisites

- Binary search on a sorted list.
- Adding up a formula over an array with decimal numbers.
