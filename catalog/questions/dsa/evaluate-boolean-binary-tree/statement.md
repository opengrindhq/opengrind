You are given the root of a binary tree that describes a true-or-false expression.

- A **leaf** holds 0 for false or 1 for true. Its answer is that value.
- Every **other node** holds 2 for OR or 3 for AND, and has exactly two children. Its answer comes from applying its operation to its two children's answers.

An OR is true when at least one side is true. An AND is true only when both sides are.

Return the answer at the root, as `true` or `false`.

<figure data-figure="question"></figure>

The tree is written in level order, with `null` for each missing child.

## Constraints

- The tree has between 1 and 1000 nodes.
- Each node holds 0, 1, 2 or 3.
- Every node has either zero or two children.
- Leaves hold 0 or 1. Every other node holds 2 or 3.
