## Pattern

Two words compared from one end, with a table of answers for every pair of positions.

## Key insight

When the next letters match, keeping both costs nothing, so take them. When they differ, one must go, and the answer is one step plus the better of the two options. The answer for a pair of positions depends only on answers for pairs just further along, so it can be filled in from the end.

## Questions that lead there

1. Suppose the next letters match. Is there ever a reason to delete one of them?
2. Suppose they do not match. Which two deletions are open to you?
3. How many different pairs of positions are there, one in each word?
4. For one pair of positions, which other pairs does its answer depend on?
5. In what order must you fill the pairs so each one is ready when you need it?
6. Which single cell holds the answer at the end?

## Traps

- **Comparing letter counts.** Ask: "Do the letters have to appear in the same order?" Let them run `anagram-trap`.
- **Skipping ahead on a mismatch.** Ask what happens when the matching letter sits later in the second word. Let them run `greedy-trap`.
- **Forgetting the leftover tail.** Ask what happens when one word runs out. Let them run `one-letter-longer`.
- **Filling the table in the wrong order.** Ask which cell must be ready before another one can be computed. Let them run `abab-baba`.

## Prerequisites

- Two-dimensional arrays.
- Recursion, and turning a recursion into a table filled from the end.
