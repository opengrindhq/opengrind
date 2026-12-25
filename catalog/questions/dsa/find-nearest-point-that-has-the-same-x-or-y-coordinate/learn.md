## Pattern

One pass over a list, keeping the best item so far, with a rule for ties.

## Key insight

Of two valid points, the farther one can never be the answer, so one kept point is enough. Reading in index order and moving only on a strictly smaller distance keeps the smallest index on a tie.

## Questions that lead there

1. Show `question`. Which points are valid? Do they need to be on both blue lines, or on one?
2. If a point shares your x, which part of the distance is 0? What is left to measure?
3. Suppose you collect every valid point and sort by distance. What does that store and put in order that nobody asked for?
4. You hold a valid point at distance 3 and read one at distance 2. Can the first one still be the answer?
5. So what is the least you must remember while reading?
6. Show `keep-closest`, then step through it. Before each step, ask whether the green point will change.
7. What should the index be before any valid point is found, so that no extra check is needed at the end?
8. Two points are equally close. Which one was read first, and should you move? Show `tie-moves`, then step through it.

## Traps

- **Moving on a tie.** Ask: "Both points are at the same distance. Which index do you return?" With `<=` the later one wins. Let them run `tie-smallest-index-trap`.
- **Asking for both coordinates.** Ask: "Does [5, 12] count when you stand at (5, 9)?" Asking for both skips it. Let them run `single-axis-match-trap`.
- **Checking one line only.** Show the picture of the version that checks one line, and step through it. Ask which line the closest point is on. Let them run `best-on-same-row`.
- **Skipping a point at distance 0.** Ask: "What if a point is exactly where you stand?" It is valid, and nothing is closer. Let them run `coincident-point`.

## Prerequisites

- Reading a list with its indexes.
- Absolute value, and Manhattan distance as steps across plus steps up or down.
