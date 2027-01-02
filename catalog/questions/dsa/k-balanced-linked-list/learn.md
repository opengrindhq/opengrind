## Pattern

Prefix sum in one variable: carry the sum of everything before the current node, and take the sum after it from the total.

## Key insight

The values before a node, its own value and the values after it make up the whole list. So once you know the total and the sum before, subtracting gives the sum after. Nothing is added up again.

## Questions that lead there

1. Show `question`. Pick a node. Which values go into each sum, and which value is in neither?
2. What is the sum before the head? What is the sum after the last node?
3. How would you check every node with no cleverness? Show `both-sides`, then step through it.
4. Look at the grid in `both-sides`. About how many additions is that for 100,000 nodes?
5. Move on one node. Which values change sides?
6. So how do you keep the sum before up to date as you walk?
7. You know the total and the sum before a node. What is the sum after it? Show `one-walk`, then step through it.
8. What do the grey cells save you?
9. Should the node's own value join the sum before it ahead of the check, or after it?
10. One node has a gap over `k`. Do you need to look at the rest? Show `stops-early`, then step through it.
11. What if a gap is exactly `k`? Show `strict-slip`, then step through it.

## Traps

- **Rejecting a gap of exactly k.** Ask: "Does at most 4 include 4?" Let them run `two-nodes-equal`.
- **Counting the node's own value in a sum.** Ask what is on each side of a list with one node. Let them run `single-node`: both sums are 0, so the gap is 0, not 7.
- **Forgetting the absolute value.** Ask: "Can two sums be a negative distance apart?" Let them run `negatives-false`: the gap at the head is 3, not -3.
- **Checking only the head.** Ask whether a later node can have a bigger gap. Let them run `falling`: the head's gap is 16, but the last node's is 24.
- **Treating an empty list as a failure.** Ask which node would fail. Let them run `example-3`.

## Prerequisites

- Walking a singly linked list from head to tail.
- Keeping a sum while you walk.
- Absolute value.
