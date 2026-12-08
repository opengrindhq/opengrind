## Pattern

Running totals along the list. Two places with the same running total enclose a stretch that adds up to zero.

## Key insight

If the running total at two places is the same, everything between them adds up to zero, so it can all go at once. Keeping the last place for each total takes care of nested runs too, because the outer cut already covers the inner ones.

## Questions that lead there

1. Pick a short list and find every run that adds up to zero. Does deleting one of them ever create a new one?
2. If you delete a run, which nodes do you need to look at again?
3. Keep a running total as you walk. What does it mean when a total comes back?
4. If the total comes back at a later node, which earlier node should the cut start from?
5. How do you make every cut in one pass, without scanning again and again?

## Traps

- **Scanning once.** After a cut, the node that follows can start a new run. Let them run `trap-after-cut`.
- **Stale running totals.** A total from a node that is already cut can still sit in the map. Let them run `trap-stale-link`.
- **Forgetting the head.** A run can start at the very first node, so something has to sit in front of it. Let them run `example-3`.
- **Empty answers.** When every node cancels out, the answer is empty, not a list with one node. Let them run `whole-list-zero`.

## Prerequisites

- Walking a linked list and changing `next` pointers.
- Running totals over an array.
- Hash maps with integer keys.
