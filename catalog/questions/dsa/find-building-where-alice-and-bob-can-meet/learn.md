## Pattern

Many queries, each asking for the first building to the right above a bar. Walk from the right with a monotonic stack, and answer each query with a binary search.

## Key insight

Once the pair is in order, each open query has a single bar: the height of the left building. A building that stands right of one at least as tall can never be the first to clear a bar. The buildings that are left grow taller to the right, so they can be searched.

## Questions that lead there

1. Show `question`. If a building is to your right and taller than yours, how many moves do you need to get there?
2. How would you answer one query with no cleverness at all? Show `walk-the-street`, then step through it.
3. How many tries can that be for 50,000 buildings and 50,000 queries?
4. Call the left building a and the right one b. When is b itself the answer? Show `one-bar` and step to the first waiting query.
5. If a is at least as tall as b, where must they meet? Which of the two heights still matters?
6. Two buildings stand right of b, and the left one is at least as tall. Can the right one ever be the first above a bar?
7. So walking from the right, which buildings can you forget? Show `hide`, then step through it.
8. What can you say about the heights of the kept buildings, from the nearest to the furthest?
9. The walk reaches a building where a query waits. How do you find its answer among the kept ones? Show `answer`, then step through it.

## Traps

- **Always looking past the right building.** Ask: "If Alice can step straight onto Bob's building, does she need to go any further?" Let them run `direct-move-trap`.
- **Taking the nearest building taller than Bob's.** Ask: "What if that building is not tall enough for Alice?" Let them run `nearest-taller-trap`.
- **Not putting the pair in order.** Ask: "What if Bob starts on the left?" Let them run `rising`.
- **Letting an equal height count as a move.** Ask: "Can you step onto a building as tall as yours?" Let them run `equal-heights`.
- **Taking the tallest kept building.** Ask: "It clears the bar, but is it the first that does?" Let them run `example-4`.

## Prerequisites

- A stack, and walking a list from the end.
- Binary search over a sorted list.
