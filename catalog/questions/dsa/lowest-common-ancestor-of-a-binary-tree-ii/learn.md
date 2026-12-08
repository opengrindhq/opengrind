## Pattern

Record the path from every item to the top, then find the first point where two paths meet.

## Key insight

The lowest common ancestor is the first node on one value's path to the root that also lies on the other value's path. Counting a value as its own ancestor covers the case where one value sits above the other. Checking that both values exist first covers the missing case.

## Questions that lead there

1. What does the path from a node up to the root look like?
2. Where do the paths of two values first meet?
3. If one value is above the other, what is its path's first shared node?
4. What should the answer be when one of the two values is not in the tree?

## Traps

- **One value missing.** Ask what the search returns when only one value is in the tree. Let them run `q-missing-trap`.
- **One value above the other.** Ask whether a node can be its own ancestor in this statement. Let them run `ancestor-trap`.

## Prerequisites

- Binary trees and traversal with a stack or recursion.
- Sets and dictionaries for parent lookups.
