## Pattern

Rebuild a structure once from its rules, keep the result, and answer many lookups against it.

## Key insight

Each node's value follows from its parent's value, so one walk from the root recovers the whole tree. Once every value is kept in a set, each `find` is a membership check. The walk is paid for once, when the object is built, and every later question costs almost nothing.

## Questions that lead there

1. What does the value of the root tell you, and what does the value of a child depend on?
2. Does a child's value depend on which side it is on? If so, how?
3. If you walk every node once, what do you have at the end, and what do the later `find` calls need from it?
4. What data structure gives a fast yes or no for a value?
5. If the tree is walked again on every `find`, how many nodes does a call visit?

## Traps

- **Giving both children the same rule.** Ask what the right child of the root should be. Let them run `right-child-trap`.
- **Stopping at a missing left child.** Ask what happens to the right subtree in that case. Let them run `right-only-chain`.
- **Starting the root at 1.** Ask what value the root holds by the rules. Let them run `full-three-levels`.

## Prerequisites

- Walking a binary tree recursively or with a stack.
- A set, and checking whether a value is in it.
