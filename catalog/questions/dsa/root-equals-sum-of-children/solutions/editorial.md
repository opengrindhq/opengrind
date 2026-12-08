## Add the two children and compare with the top node

The tree has exactly three nodes, so there is nothing to search. Read the top node's value. Add the left child's value and the right child's value. Then check whether the two are equal.

Negative values need no special care. Addition works the same for them, so `-4` and `4` are handled by the same rule.

Walk through the example `[7, 3, 4]`:

| Step | Value |
|---|---|
| Top node | 7 |
| Left plus right | 3 + 4 = 7 |
| Equal? | yes, so the answer is `true` |

The work is one addition and one comparison, whatever the values are. So the time is O(1), and the space is O(1).

Two near misses fail. Comparing with only one child ignores half the sum. Asking whether the top node is at least the sum says yes too often, because a bigger top node is not an equal one.
