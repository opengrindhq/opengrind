## Pattern

State machine dynamic programming tracking two choices per step.

## Key insight

Whether index i can be swapped or not depends solely on what was done at index i - 1. Because previous history beyond index i - 1 does not restrict index i, tracking just two state costs—the minimum swaps when index i is kept unchanged versus when index i is swapped—allows a single pass solution in constant space.

## Questions that lead there

1. If you decide whether to swap at index i, how far back in the arrays do you need to check to know if the sequence stays strictly increasing?
2. What are the two compatibility conditions between index i - 1 and index i?
3. Can both the direct and cross order conditions hold for the same adjacent pair?
4. How do you initialize the two state values at index 0?

## Traps

- **Greedy swapping on inversion.** Swapping only when an inversion occurs misses proactive swaps that avoid multiple swaps later. Run `greedy-swap-trap`.
- **Forcing one sequence smaller.** Trying to enforce that nums1 is strictly smaller than nums2 leads to unnecessary swaps. Run `smaller-first-trap`.
- **Both orders hold.** When the pair fits after the previous pair both directly and crosswise, keep both moves. Run `both-orders-hold`.
- **Wrong start cost.** Starting the swapped state at 0 hides the cost of the first swap. Run `min-size-one-swap`.

## Prerequisites

- Dynamic programming with state machines.
- Space optimization from arrays to variables.
