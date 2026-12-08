## Pattern

One pass over a linked list that rewrites nodes as it goes, with a running total for the current group.

## Key insight

The zero that opens a group is the node that should hold the group's sum. Each group closes at the next zero, so one running total and one pointer are enough.

## Questions that lead there

1. How many nodes separate two zeros in one group, and what do you need from them?
2. When you reach a zero, what has just finished, and what has just started?
3. Which node already sits where a group's answer belongs?
4. What should the running total be at the start of every group?
5. Where does the list end, and which zero should disappear?

## Traps

- **Forgetting to restart the total.** Ask what the second group's sum should be. Let them run `two-groups`.
- **Leaving the final zero in.** Ask what the last node of the answer should hold. Let them run `one-group`.
- **Missing the last group.** Ask what happens to the numbers after the last zero that opens a group. Let them run `one-group`.

## Prerequisites

- Walking a singly linked list and changing the values and links of nodes.
- Keeping a running total as you go.
