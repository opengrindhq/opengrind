## Pattern

Write the tree in an order that the reader can follow without any other information, marking every gap.

## Key insight

A string of values alone can describe many trees. Writing a placeholder for each missing child fixes the shape, and writing the nodes level by level lets the reader rebuild them in one pass.

## Questions that lead there

1. Give two different trees that have the same values in the same order. What breaks?
2. What must the string say about a node that has no left child?
3. In what order would the reader meet the nodes, if it reads the string once from the front?
4. When the reader sees a value, which node does it belong to?
5. Could a stack do the same job as a queue here? What changes?

## Traps

- **Writing only the values.** Ask how the reader would know where a missing child goes. Let them run `right-gap`.
- **Reading the right child first.** Ask which token belongs to the left child. Let them run `five-balanced`.

## Prerequisites

- Tree traversal, in level order and depth first.
- Splitting and joining strings with a separator.
