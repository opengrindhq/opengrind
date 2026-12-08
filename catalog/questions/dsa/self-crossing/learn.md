## Pattern

Path geometry where only the last few moves matter. Work out which earlier moves a new move can reach, then test those few cases with comparisons.

## Key insight

The path keeps turning the same way, so a new leg can only meet a leg close behind it. That turns a question about the whole path into a few comparisons on the five legs before the new one.

## Questions that lead there

1. Draw the first few legs on paper. Which earlier leg does a new leg hit first?
2. Which legs run in the same direction as the new leg, and which run across it?
3. If the new leg is at least as long as the leg two back, what must the leg one back look like for the new leg to cut across the leg three back?
4. Which shape of path lands exactly on the leg four back?
5. What does a spiral that wraps around to the leg five back need from its lengths?
6. How far back does a crossing ever need to look?

## Traps

- **Only the first pattern.** Ask: "Can the path turn inward and meet a leg further back?" Let them run `trap-fourth-only`.
- **Missing the wrap-around.** Ask: "Can the newest leg pass the leg three back and the leg four back and still hit something older?" Let them run `wrap-five-back`.
- **Counting only a growing leg.** Ask: "When the legs keep growing, does the path ever come back?" Let them run `increasing-spiral`.
- **Missing a touch.** Ask: "Does a path that lands exactly on its start point count?" Let them run `unit-square`.

## Prerequisites

- Coordinates on a grid and which way each move points.
- Case analysis: testing a few separate conditions in a loop.
- Seeing that a path can be checked one leg at a time, with a bounded look-back.
