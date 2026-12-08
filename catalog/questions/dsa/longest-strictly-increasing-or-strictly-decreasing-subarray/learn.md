## Pattern

One pass over the list, keeping a small record of the stretch that ends at the current entry.

## Key insight

The stretch that ends at an entry depends only on the entry before it. A climb grows when the next value is larger and starts over when it is not. A drop works the same way in reverse. Two counters that either grow or restart are enough.

## Questions that lead there

1. Write the brute force on paper. How many stretches does a list of 50 entries have?
2. Pick one entry. Which stretches can end there, and how long can each one be?
3. What does the entry just before it tell you about the stretch that ends here?
4. What happens to a climb and a drop when two neighbours are equal?
5. Can you keep only what the previous step left, instead of checking the whole stretch again?

## Traps

- **Letting equal neighbours extend a climb.** Ask: "Is 5 strictly larger than 5?" Let them run `flat-stretch-trap`.
- **Forgetting the drops.** Ask what the longest stretch is in a list that only goes down. Let them run `falling-run-trap`.
- **Forgetting that one entry counts.** Ask what the answer is for a list with one entry. Let them run `single-value`.

## Prerequisites

- Lists and a single loop over them.
- Comparing each value with the one before it.
