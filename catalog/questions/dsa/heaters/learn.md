## Pattern

For each item, find its nearest neighbour in a sorted list, then take the worst case over all items.

## Key insight

Each house only needs the heater closest to it. Once the heaters are sorted, that heater is one of the two neighbours of the house's position. Find the worst of those distances over all houses, and no smaller radius can work.

## Questions that lead there

1. For one house, which heaters could be its closest?
2. Does the closest heater always sit on the left, or can it sit on the right?
3. If the heaters are sorted, where does a house fit among them?
4. Why is the answer the largest of the nearest distances, and not the smallest?
5. How many heaters must you check for each house once the list is sorted?

## Traps

- **Looking only to the left.** Ask what a house does when a heater to its right is closer. Let them run `left-trap`.
- **Looking only to the right.** Ask what a house does when the nearest heater is behind it. Let them run `right-trap`.

## Prerequisites

- Sorting a list.
- Searching a sorted list for a position.
- Taking a maximum over a list of distances.
