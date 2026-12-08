## Pattern

Two sorted lists of ranges, and the question is where they meet. Walk both at once.

## Key insight

Look at the two current ranges. If the one that ends first cannot meet anything else from the other list in a better way, drop it. Then move on.

## Questions that lead there

1. If you pick one slot from each person, what is the shared part? How long is it?
2. Suppose the shared part is too short. Which slot can you forget about, and why?
3. What goes wrong if the lists are not in start order?
4. How many pairs does checking everything make, and can you skip most of them?

## Traps

- **Requiring more than the duration.** A slot of exactly the right length fits. Let them run `exact-fit`.
- **Walking unsorted lists.** Let them run `unsorted-inputs`.

## Prerequisites

- Sorting a list of pairs by its first number.
- Finding where two ranges overlap.
- Moving two indices through two lists at once.
