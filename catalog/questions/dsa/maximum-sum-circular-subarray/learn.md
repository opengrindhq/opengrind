## Pattern

Two running scans over a list, plus one fact about the ring: a run that wraps is the rest of the ring.

## Key insight

A run that wraps around the end is the whole ring minus one run in the middle. Its total is the ring total minus that middle run, so the best wrapping run comes from removing the smallest middle run.

## Questions that lead there

1. Forget the ring for a moment. What is the best run in a straight list, and how would you find it in one pass?
2. Which runs does that search miss on a ring?
3. When a run wraps around the end, what part of the ring is left out?
4. If you take that wrapping run out of the whole ring, what is removed?
5. How do you make the wrapping run as large as possible?
6. What goes wrong when every number is negative?

## Traps

- **Ignoring the wrap.** Ask: "Can a run start near the end and carry on at the start?" Let them run `wrap-wins`.
- **Forgetting the all-negative case.** Ask what the ring total minus the smallest run gives when that run is the whole ring. Let them run `all-negative-mixed`.
- **Letting the wrap win on an empty run.** Ask whether an empty run is allowed. Let them run `lone-negative`.

## Prerequisites

- Running sums and running extremes in one pass.
- Seeing that a ring cut at one point becomes a list.
