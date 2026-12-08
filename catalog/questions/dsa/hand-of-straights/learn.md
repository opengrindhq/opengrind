## Pattern

Work from the smallest value up. Each step is forced, so a greedy sweep finds the answer.

## Key insight

The smallest number left has no choice. It can only start a group. So every card of that number still left must start a group, and each group's cards are fixed. Once a step is taken, nothing needs undoing.

## Questions that lead there

1. What must the length of the hand be for a split to exist at all?
2. Take the smallest number in the hand. Which group can it belong to?
3. If it starts some groups, how many, and which cards does each one use?
4. After those groups are built, what is left, and what is the next number to look at?
5. What should happen when a number you need has no cards left?

## Traps

- **Dropping duplicates.** Ask: "If a number appears twice, how many groups can it help?" Let them run `trap-set`.
- **Checking only the ends of a run.** Ask: "Does a run from 1 to 3 always hold 1, 2 and 3?" Let them run `trap-endpoints`.

## Prerequisites

- Counting how often each value occurs.
- Sorting a list of numbers.
