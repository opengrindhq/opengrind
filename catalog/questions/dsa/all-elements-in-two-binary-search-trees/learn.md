## Pattern

Read each search tree smallest first, then merge two sorted lists in one pass.

## Key insight

A search tree already holds its values in order. Add a node's left side, then the node, then its right side, and the list comes out sorted. With two sorted lists, the smallest value left is always one of the two fronts.

## Questions that lead there

1. Show `question`. Where could the smallest value of all be? And the one after it?
2. What is the simplest way to get the answer, with no cleverness at all? Show `collect-then-sort`, then step through it.
3. What does that sort cost for 10,000 values? What did the trees know that we threw away?
4. Take one node. Which values in its tree must come before it, and which after?
5. So when may a node add its value? Show `walk-each-tree`, then step through it.
6. In that picture, why does the root of the first tree wait on the stack so long?
7. Now there are two sorted lists. Where can the smallest value left be?
8. What happens when one list is used up? Show `merge-fronts`, then step through it.
9. What if the two fronts are equal? Show `equal-fronts`.
10. What if one tree is empty? Trace the third example by hand: which loop never runs?

## Traps

- **Joining the two lists end to end.** Each is sorted, but they overlap. Let them run `interleaved`.
- **Stopping when one list is used up.** The other may still hold the largest values. Let them run `tail-left-over`.
- **Dropping equal values.** A value in both trees appears twice. Let them run `one-node-each`.
- **Adding the right side first.** The list comes out largest first. Let them run `one-big-both`.
- **Walking with recursion.** Ask how many calls are open at the bottom of a chain of 5000 nodes. Let them run `large-chains` in Python.

## Prerequisites

- Binary search trees: smaller values on the left, larger on the right.
- A stack: the last item put on is the first taken off.
- Big-O for sorting and for one pass over a list.
