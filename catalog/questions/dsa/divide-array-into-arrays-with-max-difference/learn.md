## Pattern

Sort the values first, so that any group that can work is a run of neighbours. Then cut the sorted list into consecutive pieces.

## Key insight

In sorted order, the group holding the smallest value can always be the three smallest values. Swapping in those values never makes a group wider, so if any split works, the consecutive triples work too.

## Questions that lead there

1. Which values could share a group with the smallest value? Would you rather pick neighbours or far-away values?
2. What is the span of a group, and which two values decide it?
3. If the input is in an arbitrary order, what can you do to make neighbours line up?
4. After the first group is set, does the same argument apply to the rest?
5. What should you return as soon as one group fails?

## Traps

- **Cutting in the given order.** Ask: "Are values that are close together next to each other in the input?" Let them run `unsorted-trap`.
- **Checking neighbouring gaps only.** Ask whether a group can have two small gaps and still span more than the allowed limit. Let them run `neighbour-gap-trap`.

## Prerequisites

- Sorting and reading the result as a range of values.
- Thinking about an exchange argument: if one choice can be swapped for another without making things worse, the swap is safe.
