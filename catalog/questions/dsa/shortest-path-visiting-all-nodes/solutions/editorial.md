## Try every order of first visits

Any walk that touches every node first reaches them in some order. The walk between two consecutive first visits is at least the shortest distance between those two nodes, and you can always follow that shortest path. So the answer is the smallest total, over all orders, of the shortest distances between consecutive nodes.

Find the shortest distance between every pair with Floyd-Warshall, then try each order. That is O(n! * n) time, which is fine for three or four nodes and far too slow at twelve.

## Search over states

Keep the walk's situation in the state: the node you are standing on, and the set of nodes you have touched. Each edge you cross moves you to a new state and costs one step. Since every step costs the same, a breadth-first search finds the first state whose set is full, and that is the shortest walk.

Start from every node at once, each with its own set holding only that node. There are n times 2^n states, and each one looks at its neighbours, so the work is O(n^2 * 2^n) time and O(n * 2^n) space. At twelve nodes that is about 50,000 states.

Take the second example, a tree of five nodes where node 0 joins 1 and 2, node 1 joins 3, and node 2 joins 4. The search starts at 3 with the set {3}. It moves to 1, then 0, then 2, then 4. The set becomes full on the fourth move, so the answer is 4.

Leaving the set out of the state is the usual bug. A walk that comes back to a node it has already touched can still reach new nodes, so only the pair of node and set tells you whether a state is new.
