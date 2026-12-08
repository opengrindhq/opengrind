## Pattern

One left edge and one right edge that both move right, with the largest and smallest values of the window kept at hand.

## Key insight

If a window is valid, every run inside it is valid too. So for each right edge, the valid starts form a block that ends there, and the left edge never needs to move back. When a new value makes the window too wide, only the left edge moves, until the window is valid again.

## Questions that lead there

1. How many runs does the brute force check for 100,000 values?
2. If a run is valid, what can you say about the runs inside it?
3. For one right edge, which starts are valid? Do they form a block?
4. When a new value breaks the span, which value has to leave: the largest, the smallest, or both?
5. How can you know the largest and smallest of a moving window without scanning it each time?

## Traps

- **Checking only the first value.** Ask: "Does a new value only need to be close to the first value?" Let them run `middle-gap-trap`.
- **Restarting at the new value.** Ask what happened to the shorter runs that still end here. Let them run `restart-trap`.
- **Forgetting single values.** Ask how many runs a one-value list has. Let them run `single-huge`.
- **A gap of exactly 2.** Ask whether "at most 2 apart" includes 2. Let them run `two-edge-gap`.

## Prerequisites

- Arrays, and two indexes that move through them.
- Keeping a running minimum and maximum.
- Deques: queues you can add to and remove from both ends.
