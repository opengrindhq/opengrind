## Pattern

Stepping to the next item in an ordering, by changing as little of the list as possible.

## Key insight

Only the right end of the list needs to change for the next arrangement. Everything to the right of the first place that can grow is already at its largest, so it is simply reset to its smallest order.

## Questions that lead there

1. Reading from the right, where does the list stop being in its largest order?
2. Which value should take that place, and why not the first larger one you meet?
3. After that swap, in what order should the values to the right sit?
4. What does a list in its largest order turn into?
5. Why do repeated values matter when choosing the smallest larger value?

## Traps

- **Swapping with the first larger value.** Ask whether the swap should use the smallest larger value. Let them run `first-bigger-trap`.
- **Leaving the tail in its old order.** Ask what order the values to the right must be in after the swap. Let them run `tail-not-reversed`.
- **Swapping with the leftmost of several equal targets.** Ask which copy to use when the smallest larger value appears twice. Let them run `equal-swap-targets`.
- **Forgetting the wrap-around.** Ask what the answer is when the list is already in its largest order. Let them run `wrap-around-descending`.

## Prerequisites

- Lexicographic order on lists.
- Swapping values and reversing a range in place.
