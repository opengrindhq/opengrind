## Pattern

A sum over neighbouring pairs, where each pair's cost comes from a geometric rule.

## Key insight

With diagonal steps, one second closes one unit of each gap. A leg is done once its larger gap is closed, and the smaller gap is closed along the way. So the cost of a leg is the larger of its two gaps.

## Questions that lead there

1. For (0, 0) and (3, 4), how many diagonal steps can you take before one gap is used up?
2. After those steps, how far is left to go, and in which direction?
3. If you counted horizontal and vertical steps separately, would a diagonal step ever save time?
4. Does the walk have to pass through the middle points, or can it skip them?
5. What is the cost of one leg in terms of its two gaps?

## Traps

- **Adding the gaps.** Ask: "Does a diagonal step count once or twice?" Let them run `manhattan-trap`.
- **Measuring from start to end.** Ask: "Does the walk visit every point in the list, in order?" Let them run `back-and-forth`.

## Prerequisites

- Absolute values and differences of coordinates.
- Walking a list in neighbouring pairs.
