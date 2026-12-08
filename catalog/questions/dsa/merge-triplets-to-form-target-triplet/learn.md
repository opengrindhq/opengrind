## Pattern

Discard anything that can never help, then check whether the useful part adds up to the target.

## Key insight

A move only raises numbers. So a triplet that is bigger than the target in any spot can never be used, not even as a source. Every usable triplet is at or below the target, and the largest value in each spot among them is the best you can build. The target can appear exactly when that combined triplet equals the target.

## Questions that lead there

1. Does a move ever lower a number?
2. If a triplet is bigger than the target in one spot, what can it do to the target's spot?
3. Once the bad triplets are gone, what does a move give you on the good ones?
4. What is the best triplet you can build from the good ones, spot by spot?
5. How do you check that the best triplet matches the target?

## Traps

- **Looking for an exact match.** Ask: "Does the target have to already be in the list?" Let them run `exact-not-needed`.
- **Matching each spot on its own.** Ask: "Could the triplet that gives you the first number also be too big in the last spot?" Let them run `one-overshoot-trap`.
- **Keeping an overshoot triplet.** Ask: "If one triplet is too big in a spot, should it still be part of the maximum?" Let them run `overshoot-ignored`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running maximum.
- Saying why a filter is safe, at least informally.
