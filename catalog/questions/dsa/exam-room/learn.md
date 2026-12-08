## Pattern

Track the gaps between people, not the seats, and pick the best gap each time someone sits.

## Key insight

A gap between two people has one best seat, and its distance depends only on the two people at its ends. When someone sits, one gap splits into two. When someone leaves, two gaps merge into one. Every other gap stays as it was.

## Questions that lead there

1. How many seats can the row have? Could you store a status for each one?
2. When a student sits down, which distances in the row change?
3. Inside a gap between two students, where is the best seat, and how far is it from each of them?
4. On each seat call, which gap do you need? How can you find it without looking at all of them?
5. When a student leaves, which two gaps stop existing, and which new one appears?
6. A gap you queued earlier may have been split since. How would you tell, and what would you do with it?

## Traps

- **Forgetting the far end.** Ask: "Can the second student sit at the last seat?" Let them run `far-end`.
- **Letting the later seat win a tie.** Ask: "Two seats are equally far. Which one does the rule pick?" Let them run `tie-lowest`.
- **Forgetting the empty room after a leave.** Ask: "What does the row look like once the last student leaves?" Let them run `empty-again`.

## Prerequisites

- Sorted collections, and what a heap gives you that a sorted list does not.
- Saying why a gap's best seat depends only on its two ends.
