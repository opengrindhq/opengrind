## Pattern

One pass over a linked list that rewrites nodes as it goes, with a running total for the current group.

## Key insight

The zero just before a group is a spare node, already in the right place for that group's sum. Write the total there when the group ends, then link that node to the next zero.

## Questions that lead there

1. Show `question`. How do you know that a group has ended?
2. What would you keep while you walk through one group?
3. Say you put each sum in a new node. How many new nodes is that for a list with 100,000 groups?
4. Show `opening-zeros` up to the groups. How many nodes must the answer have, and in what order?
5. Which nodes already in the list could hold those sums? Now show the opening zeros.
6. What happens to the last zero? Show the final stage.
7. When you reach a zero, which node do you write to, and where should that node link next?
8. What must be true of the total before the next group starts? Show `walk`, then step through it.
9. You are changing the list while walking it. Why can't that break the part you still have to read?
10. What would the second sum be if the total carried on? After they answer, show `never-restarted`, then step through it.

## Traps

- **Forgetting to restart the total.** Ask what the second group's sum should be. Let them run `two-groups`.
- **Leaving the final zero in.** Ask what the last node of the answer should hold. Let them run `one-group`.
- **Missing the last group.** A loop that stops on the last node never writes the sum before it. Ask which zero closes the last group. Let them run `one-group`.

## Prerequisites

- Walking a singly linked list and changing the values and links of nodes.
- Keeping a running total as you go.
