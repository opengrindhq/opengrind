## Pattern

Dynamic programming over positions, where each position looks back over a sliding window of the last few positions.

## Key insight

The cheapest cost to reach an index is the best over the indices within reach, plus that jump's cost. The jump's cost is a difference of heights, so it depends on which side of this height the earlier index sits. Split the window that way, and each side becomes a plain minimum over a block of heights.

## Questions that lead there

1. Which earlier indices can make a jump to this one?
2. If you jump from a cheaper index, what does the final cost depend on besides that index's cost?
3. Is the cheapest next jump always part of the cheapest route? Try a small case by hand.
4. When a jump goes up in height, what is its cost in terms of the two heights? What about when it goes down?
5. If you sort the heights once, which earlier indices form a block you can query all at once?
6. As you move on, which indices leave the window, and how do you take them out?

## Traps

- **Always taking the cheapest next jump.** Ask whether a cheap jump can leave you stuck with an expensive one later. Let them run `greedy-trap`.
- **Forgetting that jumps can be short.** Ask which jump lengths are allowed. Let them run `skip-needed`.
- **Zero costs.** Ask what a jump between two equal heights costs, and whether a route can be free. Let them run `all-zero`.

## Prerequisites

- One-dimensional dynamic programming.
- Prefix and suffix minimums, and sorting indices by a key.
- Segment trees, or a willingness to learn them.
