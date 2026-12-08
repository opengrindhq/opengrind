## Pattern

Build every subset by deciding one value at a time, and merge the branches that would build the same subset.

## Key insight

Equal values make equal branches. When the list is sorted, the copies of a value sit together, so at each level only the first copy is offered as a choice. A later copy is still allowed one level deeper, which is what lets a subset hold the value twice.

## Questions that lead there

1. How many subsets does a list of n distinct values have? What changes when two values are equal?
2. If you pick the first 4 and then pick the second 4 at the same level, what subset do you build? Could you have built the same subset another way?
3. What must be true about the list for equal values to be next to each other?
4. At one level, which copies of a value should you still be allowed to choose?
5. How does the rule change one level deeper, after you have already chosen a copy?

## Traps

- **Equal values far apart.** The skip needs the copies next to each other. Let them run `gapped-repeats`.
- **Skipping every repeat.** A repeat one level deeper is a real choice. Let them run `pair-then-larger`.
- **The same subset twice.** A list of all equal values gives only one subset per count. Let them run `all-equal`.

## Prerequisites

- Recursion that adds a value, recurses, then takes it back.
- Sorting a list so that equal values are together.
- Subsets of a list as yes or no choices.
