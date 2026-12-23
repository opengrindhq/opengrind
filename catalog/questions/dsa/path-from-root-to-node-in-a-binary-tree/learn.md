## Pattern

Record each node's parent in one pass, then climb from the target to the root. The input links go down only, so we build the links that go up.

## Key insight

Going down, a node can have two children, and nothing says which side holds x. Going up there is no choice: every node except the root has exactly one parent. So climb from x to the root, then reverse.

## Questions that lead there

1. Show `question`. Which entries of the list are the children of 10, and how do you know?
2. Standing at the root, can you tell whether x is on the left or on the right?
3. What is the simplest search you could try? Show `dead-ends`, then step through it.
4. Which nodes in that path don't belong, and why are they still there?
5. Now stand at x. How many ways are there to go up?
6. The list never names a parent. When could you write one down? Show `parents`, then step through it.
7. In that picture, how do we know which node the next pair belongs to?
8. With every parent known, how do you get from x to the root? Show `climb`, then step through it.
9. In which order did the climb meet the nodes, and what is left to do?
10. What would it cost to scan the whole list for the parent at every step up?

## Traps

- **Keeping dead ends.** Ask what happens to a node the search has backed out of. Let them run `dead-end-left-trap`.
- **Forgetting to reverse.** Ask which end of the path the climb meets first. Let them run `left-chain`.
- **Dropping the root.** Ask whether the climb adds a node before or after it checks for the end. Let them run `single-node`.
- **Reading -1 as a node.** A missing child gets no pair of its own, so putting it in line shifts every later pair. Let them run `right-chain`.

## Prerequisites

- What a binary tree is, and level order: top level first, left to right.
- A queue: first in, first out.
- A hash map from a key to a value.
