## Pattern

Search over the answer. Ask whether a given answer can be reached, and use that yes-or-no check to narrow down the right value.

## Key insight

If m balls fit with every gap at least d, they also fit with every gap at least d minus one. So the answers switch from yes to no only once, and halving the range finds that switch. The check for a fixed d is greedy: after sorting the baskets, take each basket that is at least d from the last ball placed.

## Questions that lead there

1. For a fixed gap d, how would you place the balls one after another?
2. Why does sorting the baskets make that greedy placement safe?
3. If m balls fit at gap d, do they also fit at a smaller gap?
4. So what does a yes-or-no check tell you about where the answer lies?
5. If you halve the range of possible gaps each time, how many checks do you need?

## Traps

- **Walking the baskets in the order given.** Ask: "What if the first basket in the list is not the leftmost one?" Let them run `scattered-four`.
- **Off by one at the boundary.** Ask: "If two balls are exactly d apart, is that a fit?" Let them run `gap-exact`.

## Prerequisites

- Sorting, and why a sorted order makes greedy placement easy.
- A binary search over a range of numbers.
