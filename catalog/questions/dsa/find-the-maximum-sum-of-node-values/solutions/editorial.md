## Try every set of edge moves

Each edge is either used or not. Using the same edge twice undoes itself, so there are 2^(n - 1) choices. For each choice, apply the moves to the values and add them up. Keep the largest sum. This is correct, but every extra edge doubles the work: O(2^n * n) time, O(n) space.

## Take every gain, then fix one node

Look at each node alone. XOR with `k` gives one value and keeping the value gives another. Take the larger of the two. If every node could be changed on its own, that total would be the best possible.

A move changes two nodes at once, though, so the number of nodes that end up changed must be even. Count the nodes whose value grew. If that count is even, the total stands.

If the count is odd, one node has to keep its smaller value. Changing a single node's choice costs the gap between its two values, so pick the smallest gap. The tree is connected, so any even set of nodes can be changed by some sequence of moves, and this total is reachable.

Walk through `nums = [4, 9, 6, 3]` with `k = 5`. The XOR values are 1, 12, 3 and 6. Node 0 keeps 4, node 1 takes 12, node 2 keeps 6, and node 3 takes 6. Two nodes gained, which is even, so the answer is 4 + 12 + 6 + 6 = 28. The edge `[1, 3]` alone reaches it.

This takes one pass over the values: O(n) time, O(1) extra space.
