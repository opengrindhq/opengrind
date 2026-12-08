## Pattern

Turn the question around: fix the number of drops and ask how much the drops can settle, then search for the least drops that settle enough.

## Key insight

With a fixed number of drops, each drop either breaks an egg or leaves every egg in hand. So the floors you can settle depend only on how many drops are left and how many eggs you still have. That count grows as the drops grow, so the smallest drop count that covers the tower can be searched for.

## Questions that lead there

1. With one egg, what is the only safe plan? How many drops does it take for 5 floors?
2. With two eggs, what happens to your plan after the first egg breaks?
3. If an egg survives a drop, which floors are left, and how many eggs do you still have?
4. Fix a number of drops. How many floors can one egg settle? How many can two?
5. Can the count for m drops and k eggs be built from the counts for m - 1 drops?
6. Once you can count the floors for a given number of drops, how do you find the fewest drops that cover all n floors?

## Traps

- **Treating eggs as unlimited.** Ask: "After the first egg breaks, can you still halve the floors?" Let them run `one-egg-five`.
- **Stopping one drop late.** Ask: "If the drops settle exactly all the floors, do you need one more?" Let them run `two-eggs-exact`.

## Prerequisites

- Recurrences over a small table, and how a minimum over choices works.
- Binary search over a monotone answer.
- Counting choices of i items from m, and how the sum of those counts grows.
