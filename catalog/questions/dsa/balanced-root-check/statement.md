You are handed a tree whose node values are integers, serialized as the list `values` in level order. Work out whether the depth of the left branch under the root matches the depth of the right branch under the root. Return true when they match and false otherwise. Only those two branches are compared; imbalances deeper down are ignored.

Depth of a branch counts the nodes along its longest downward route, so an empty branch has depth 0 and a lone node has depth 1. An absent child leaves its side empty.

Layout of the list: the first entry is the root, or -1 when there is no tree at all. After that, every node that exists contributes two entries, visited row by row from the top and left to right within a row: first its left child, then its right child, with -1 for an absent child. Absent nodes contribute no entries.

## Constraints

- The list has 1 plus 2 times the number of nodes entries, so its length is odd.
- `1 <= values.length <= 100000`
- Each node value is an integer from `0` to `10^4`; `-1` only marks a missing node: a missing child, or a missing root when the list is just `[-1]`.
