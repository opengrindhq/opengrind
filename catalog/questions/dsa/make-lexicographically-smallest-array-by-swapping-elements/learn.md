## Pattern

Group the values that can reach each other, then fill each group's positions with its values in order.

## Key insight

Swaps chain. Two values can end up in the same place when every neighbour between them, in sorted order, is within the limit. So the groups are runs of the sorted values with no big gap, and each group can be sorted into its own positions.

## Questions that lead there

1. If 3 can swap with 5 and 5 with 8, can 3 reach the spot of 8?
2. Which pairs of positions can you join? How many pairs is that for 100,000 values?
3. Put the values in order. When do two neighbours belong to different groups?
4. Inside one group, which position should get the smallest value?
5. What does each group need to know, besides its values?

## Traps

- **Only neighbouring positions.** Ask: "Must two values sit next to each other in the list to swap?" Let them run `neighbour-trap`.
- **Comparing with the block's first value.** Ask whether a long chain of close values can be one group, even when its first and last values are far apart. Let them run `block-start-trap`.
- **Equal values.** When values are equal, they can always trade. Ask what that does to the groups. Let them run `all-equal`.

## Prerequisites

- Sorting a list of indices by the value at each index.
- Grouping neighbours in a sorted list.
- Union-find, at least as a way to think about connected groups.
