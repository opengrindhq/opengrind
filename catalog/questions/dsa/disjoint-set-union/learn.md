## Pattern

Keep groups as trees. Each group has one representative, and two elements are together when they reach the same one.

## Key insight

A single parent link is not enough to answer "same set?", because the parent may not be the representative. Walk up to the representative, and merge only representatives. Attaching the smaller tree under the larger one keeps the walks short.

## Questions that lead there

1. If two elements are in the same set, what do they have in common?
2. Is an element's direct parent always its set's representative?
3. When you merge two sets, which two elements should you look at, and why?
4. Which of the two trees should go under the other, and why does that matter?
5. What happens to an element's set if you change the parent of its representative?

## Traps

- **Comparing direct parents.** Ask: "Are 1 and 3 together, if 1 goes to 0 and 3 goes to 2, and 0 and 2 are joined?" Let them run `direct-parent-trap`.
- **Overwriting a link.** Ask: "When you point 0 at 2, what happens to the link from 0 to 1?" Let them run `overwritten-link-trap`.

## Prerequisites

- Trees stored as parent arrays.
- Recursion or loops for walking up a chain.
- Why an operation count that is almost constant still needs a careful balance rule.
