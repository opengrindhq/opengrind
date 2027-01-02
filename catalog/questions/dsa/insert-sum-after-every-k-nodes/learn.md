## Pattern

One walk over a linked list that keeps a total for the current group and inserts a node when the group ends.

## Key insight

A group needs only its count and its total. Set both back to zero after each insert, and the next sum holds its own group and nothing else.

## Questions that lead there

1. Show `question`. Which nodes does each blue node add up? Why does the last group get one too?
2. How would you do this with an array, without touching the list? Show `cut-groups`, then step through it.
3. How much extra memory does that take for 500,000 nodes?
4. When you reach the end of a group, what do you need to know about the nodes you passed? Do you need each value?
5. You have a full group and a new node. Where does the new node point, and what do you lose if you change the old link first?
6. Which node do you visit next, the new one or the one after it? Show `grow-group`, then step through it.
7. What must happen to count and total before the next group starts? What if only count changes? Show `total-carried`, then step through it.
8. The walk is over. How do you know whether one more node is needed, and where does it go?

## Traps

- **Carrying the total on.** Ask which nodes the second sum covers. Let them run `exact-groups`.
- **Counting the new node.** Ask where the walk goes after an insert. Let them run `example-1`.
- **Forgetting the short last group.** Ask what happens when k is longer than the list. Let them run `k-beyond-length`.
- **Always adding a node at the end.** Ask what the last sum would cover when the groups come out even. Let them run `three-exact`.

## Prerequisites

- Walking a linked list and inserting a node after a given one.
- Adding up values in a loop.
