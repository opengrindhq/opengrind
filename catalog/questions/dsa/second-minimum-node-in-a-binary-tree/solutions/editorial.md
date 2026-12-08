## Walk down, stop at larger values

The root holds the smallest value in the tree, because every parent holds the smaller of its children. So the answer is the smallest value above the root's value.

Walk the tree from the root. A node that holds the root's value may hide the answer below it, so keep going down through its children. A node that holds a bigger value is a candidate, and nothing below it can be smaller, since every parent holds the smaller of its children. So record it and stop there. Keep the smallest candidate seen. If no candidate is found, the answer is -1.

On the first example, `[5, 5, 7, 5, 9, 7, 8]`, the root holds 5. Its left child also holds 5, so the walk goes on below it. The left child's children are a 5 and a 9. The 5 has no children. The 9 is a candidate, and the walk stops there. The root's right child holds 7, another candidate, and the walk stops there too. The smallest candidate is 7, so the answer is 7.

Each node is visited at most once, so the time is O(n) for the at most 25 nodes. The stack holds at most the depth of the tree plus one, so the space is O(h), which is O(n) for a tall tree and small here.

A walk that visits every node and sorts the values also works, but it has to skip the repeated smallest values. Stopping at larger values is simpler and uses the rule the statement gives.
