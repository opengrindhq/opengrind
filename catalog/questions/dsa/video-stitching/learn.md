## Pattern

A greedy sweep over intervals: grow the covered part from the start, always with the usable clip that ends last.

## Key insight

The time just after the cover must be shown by a clip that starts inside it, or right at its end. Of those clips, the one that ends last shows everything new the others would. So taking it is always safe.

## Questions that lead there

1. Show `question`. Which clips can show the very start of the event?
2. How would you find the answer with no cleverness at all? Show `every-set`, then step through it.
3. How many sets are there with 100 clips?
4. Many sets share the same beginning. What could we remember about each beginning? Show `prefixes`, then step through it.
5. At second 7 two clips could come last. Why does the one that starts at 2 win?
6. Now build forward. The cover ends at 4 in the fourth example. Must the next clip start exactly at 4?
7. Of the clips that start by 4, which one do you take, and what do you lose by leaving the others?
8. If two clips start at the same point, do we need both? Show `by-start`, then step through it.
9. When do we have to commit to a clip, and when is it enough to remember one? Show `sweep`, then step through it.
10. After two clips, could any other two clips have covered more?
11. What if the furthest end is no further than the point we are at? Show `gap`, then step through it.
12. Does the first clip in the list that fits do just as well? Show `first-fit`, then step through it.

## Traps

- **Starting exactly at the end.** Ask: "Do the clips have to meet end to end, or can they overlap?" Let them run `overlap-needed`.
- **Taking the first clip that fits.** Ask: "Could another clip get further from the same point?" Let them run `first-fit-trap`.
- **Taking the furthest end anywhere.** Ask whether the time before that clip's start is covered. Let them run `late-start`.
- **Returning the count without checking the cover.** Ask what the count means if the walk got stuck on the way. Let them run `gap-in-middle`.

## Prerequisites

- Intervals as start and end pairs, and what a gap between two of them means.
- A single pass over a list while keeping the largest value so far.
- Saying why a greedy step is safe, at least informally.
