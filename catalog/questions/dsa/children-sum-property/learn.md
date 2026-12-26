## Pattern

A breadth-first walk that runs one small check at every parent. A parent is a node with at least one child.

## Key insight

A parent's rule uses only its own children. So one sum at each parent, with zero for a missing child, settles the whole tree. No parent can be left out, because it could be the only one that breaks the rule.

## Questions that lead there

1. Show `question`. Which nodes have a sum to check, and which have none?
2. What does the root's check need to know? Does it need the 2 and the 1?
3. The root passes. What does that tell you about the 3?
4. How can you visit every node once? What has to be remembered while you do?
5. Show `walk`, then step through it. Why does the 3 take part in two checks? Why is the 4 not checked?
6. Show `deep-break`, then step through it. What does a missing child add? When is it safe to stop early?
7. Show `skipped`, then step through it. How many parents did this version check? What went unseen?
8. When is it safe to say true?
9. How many nodes can be waiting in the queue at once?

## Traps

- **Checking the root only.** Ask whether a root that passes says anything about the parents below it. Let them run `chain-false`.
- **Looking at the left child only.** Ask what the right child adds to the sum. Let them run `right-carries`.
- **Skipping a parent with one child.** Ask what a missing child counts as. Let them run `single-child-fail`.

## Prerequisites

- Binary trees: root, parent, child and leaf.
- Visiting every node with a queue or a stack.
