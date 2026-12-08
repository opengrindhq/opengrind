## Pattern

Compare a short fingerprint of each window, and look at the real characters only when fingerprints agree.

## Key insight

A window's fingerprint can be updated in constant time as the window slides by one place. Equal strings always have equal fingerprints, so no match is missed. Different strings can share one, so a match is only confirmed by comparing the characters.

## Questions that lead there

1. How many characters does the brute force compare in the worst case?
2. When the window moves one place, which characters change?
3. Can you turn the old number for the window into the new one, using only those characters?
4. If two windows have the same number, what does that prove, and what does it leave open?
5. What must you do with the last window, and how is it reached?

## Traps

- **Stopping one place early.** Ask where the last window starts. Let them run `end-match-trap`.
- **Trusting the number.** Ask whether equal numbers prove equal strings. Let them run `hash-collision-trap`.

## Prerequisites

- Substring comparison and the brute force search.
- Modular arithmetic.
