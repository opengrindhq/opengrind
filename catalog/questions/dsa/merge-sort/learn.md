## Pattern

Divide and conquer: split the list in half, sort each half the same way, then merge the two sorted halves in one pass.

## Key insight

When two halves are sorted, the smallest value left is always at the front of one of them. So one comparison puts one value in its final place in the merge.

## Questions that lead there

1. Show `question`. How would you sort these by hand, one value at a time?
2. Show `insertion`, then step through it. What does each blue cell cost, and which value cost the most?
3. How many moves could that be for 50,000 values in falling order?
4. Show `one-merge` at the start. Suppose someone hands you both halves already sorted. Where can the smallest value of the whole list be?
5. You take that value out. Where can the next smallest be? Step through it, and ask which value goes out before each step.
6. One half is now empty. What do you do with the values still waiting in the other?
7. Who sorts the halves for you? When is a part so short that nothing needs doing?
8. Show `whole-sort` at the start. Which parts are already sorted, and why? Then step through it. Which call merges next?
9. How many levels does the tree have for `n` values, and how much is copied on each?

## Traps

- **Leaving values behind.** Ask: "When the left half is empty, which values are still waiting, and who copies them?" Let them run `two-in-order`.
- **A fixed end marker.** Ask: "What is the largest value this list can hold, and does your marker beat it?" Let them run `above-sentinel`, then `value-limits-small`.
- **A split that never ends.** Ask: "What do the two halves of a single value look like?" Let them run `single-value`.
- **Stuck on equal fronts.** Either can go first here. Step the tree of calls to the comparison of two equal values, and ask what would change if they were records.

## Prerequisites

- Recursion, and a base case that stops it.
- Walking through two lists at once, with one position in each.
