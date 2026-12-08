## Pattern

Check every node against its own children, one node at a time.

## Key insight

The rule is local. A node with children passes when its value equals the sum of its two children, a missing child counting as zero. Leaves have no rule. Because each node's rule only involves its direct children, one walk that checks every such node decides the whole tree.

## Questions that lead there

1. Which nodes have a rule to check, and which are exempt?
2. What does a missing child add to the sum?
3. Does the rule for one node depend on its grandchildren or only its children?
4. If the root is correct, what can you say about the nodes below it?
5. How many nodes must you look at, and how many times?

## Traps

- **Skipping a node with one child.** Ask what a missing child counts as. Let them run `single-child-fail`.
- **Looking at the left child only.** Ask what the right child adds to the sum. Let them run `right-carries`.
- **Checking the root only.** Ask whether a correct root guarantees the nodes below it. Let them run `chain-false`.

## Prerequisites

- Binary trees and a walk that visits every node.
- Summing values with missing children treated as zero.
