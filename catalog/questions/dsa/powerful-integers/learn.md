## Pattern

Build a small set of candidates from the structure of the problem, instead of testing every number.

## Key insight

Every answer is one power of x plus one power of y, and only a few powers fit under the bound. Listing those powers and combining them gives every answer with few sums to check. A set removes the repeats that different combinations produce.

## Questions that lead there

1. How many values would a check-every-number approach test when the bound is a million?
2. What does a candidate look like? How many powers of 2 are at most a million?
3. Can the same number come from two different combinations? What should happen to it?
4. What happens to a base of 1, and how many powers does it have?
5. Is a sum equal to the bound allowed?

## Traps

- **Base of 1.** Ask: "What is 1 raised to the power 5?" Let them run `base-one-both`.
- **Repeats.** Ask: "Can two different pairs of powers give the same number?" Let them run `equal-bases`.
- **Matching exponents.** Ask: "Must the two exponents be equal?" Let them run `mixed-exponents`.
- **The bound itself.** Ask: "Is a sum equal to the bound too large?" Let them run `exact-bound`.

## Prerequisites

- Powers of a whole number, and how fast they grow.
- Sets, and removing duplicates from a list.
