## Pattern

Linear scan maintaining running extremum with tie-breaking.

## Key insight

A point is valid when `px == x or py == y`. By scanning through the array once and using a strict inequality check (`dist < best_dist`), we automatically keep the earliest encountered point whenever two points tie in distance.

## Questions that lead there

1. When is a point considered valid? Can it share just one coordinate?
2. How do you compute Manhattan distance when one of the coordinates is already identical?
3. How should ties be broken when multiple valid points have the same distance?
4. How does using `<` versus `<=` affect which index is returned on a tie?

## Traps

- **Updating on equal distance:** Using `<=` updates to the latest index, violating the rule that the smallest index wins ties, as tested in `tie-smallest-index-trap`.
- **Requiring both coordinates:** Requiring both `px == x` and `py == y` only finds points at the exact same location, ignoring all other valid points along the axes, as in `single-axis-match-trap`.

## Prerequisites

- Array iteration with index tracking.
- Manhattan distance calculation.
