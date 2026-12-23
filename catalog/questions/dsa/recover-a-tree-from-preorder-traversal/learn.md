## Pattern

A stack that holds the path from the root to the latest node, while a preorder listing is read once from left to right.

## Key insight

When a node arrives at depth `d`, everything written earlier at depth `d` or deeper is finished. Cut those nodes from the path, and the last one left is the parent.

## Questions that lead there

1. Show `question`. How does the string say that 1 is deeper than 3?
2. The 6 is written right after the 1. Why isn't 6 a child of 1?
3. What do you know about a parent's place in the string, and about its depth?
4. Several earlier nodes may have the right depth. Which one is the parent, and why?
5. Show `scan-back`, then step through it. What happens to the grey nodes?
6. When 12 arrives at depth 2, can any later node still hang from 7 or 2?
7. So which nodes do you need to keep? How many can there be at each depth?
8. Show `keep-path`, then step through it. What does the cut leave at the end?
9. How do you know whether the new node goes on the left or the right?

## Traps

- **Hanging each node from the one written just before.** Ask who the parent is when that node was a leaf. Let them run `mixed-small`.
- **Cutting one node too few.** Ask what is last on the path when a sibling arrives. Let them run `sibling-trap`.
- **Reading one digit as the whole value.** Ask what the string looks like for a value of 12. Let them run `top-values`.
- **Putting a lone child on the right.** Ask which side the statement gives it. Let them run `single-child-trap`.

## Prerequisites

- Binary trees and preorder: a node, its left subtree, its right subtree.
- A stack: add to the end, remove from the end.
- Reading a number from a string digit by digit.
