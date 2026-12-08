You are given the root of a binary tree. Report every subtree that occurs more than once.

A subtree is a node together with everything below it. Two subtrees count as the same when their shapes match and each pair of matching nodes holds the same value. A subtree can sit inside a larger subtree that also repeats, and it still counts on its own.

Return one root for each kind of subtree that occurs more than once. Any copy's root is fine, because a returned root is judged by the subtree below it. The order of the answer does not matter. If no subtree repeats, return an empty list.

## Constraints

- The number of nodes is from 1 to 5,000.
- Each node holds an integer from -200 to 200.
