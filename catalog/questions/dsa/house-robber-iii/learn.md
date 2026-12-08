## Pattern

Work bottom-up through a tree, with each subtree reporting two answers to its parent.

## Key insight

A chest's choice only affects the chests directly joined to it, its parent and its children. So every child gives its parent two numbers: its best total when it is opened, and its best total when it is shut. The parent uses the child's shut total if it is opened, and the better of the child's two totals if it is shut.

## Questions that lead there

1. Write the brute force for one chest. How many choices does a tree of 10,000 chests create?
2. Which other chests does one chest's choice affect? Why does that limit the work you need to do?
3. If you knew, for each child, the best total with it opened and with it shut, how would you combine them with the root?
4. What is the answer if the root is shut? Which child numbers can you use?
5. Why must every child be settled before its parent?

## Traps

- **Taking the richest chest first.** Ask what that chest blocks. Let them run `richest-root-trap`.
- **Forgetting that a shut child can still be opened or shut.** Ask what a skipped chest allows below it. Let them run `skip-children-trap`.

## Prerequisites

- Recursion over a tree: visiting the left and right subtrees, then combining results.
- Two cases per node, and a clear statement of what each case forbids.
