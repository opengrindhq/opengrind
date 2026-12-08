## Sweep the edges until nothing changes

Keep a record of the vertices reached from the source, starting with just the source. Go through every edge in turn. If one end of an edge is reached and the other is not, mark the other end as reached too. Repeat full passes over the edge list until a pass changes nothing. The destination is reached exactly when it is marked at the end.

Each pass costs O(m) time for m edges. The number of passes can be as large as n, because a pass only follows the edges in the order they are listed, and a long path listed from the far end can add just one vertex per pass. That makes the worst case O(n * m) time and O(n) space. It gives the right answer, but it is slow on a long path.

## Walk outward from the source

Build a list of neighbours for every vertex. Each edge goes into both of its ends' lists, since it can be followed either way. Then start a stack at the source and mark it as seen. Pop a vertex, return true if it is the destination, and otherwise push each unseen neighbour and mark it. When the stack empties, the destination was not reached.

Walk through the first example, `n = 5`, `edges = [[0, 2], [2, 4], [1, 3]]`, `source = 0`, `destination = 4`. The neighbour lists are 0: [2], 1: [3], 2: [0, 4], 3: [1], 4: [2]. The stack starts as [0]. Popping 0 pushes 2. Popping 2 pushes 4. Popping 4 finds the destination, so the answer is true. The edge from 1 to 3 is never followed.

Building the lists takes O(n + m) time, and each vertex is popped once while each edge is looked at from both ends. The total is O(n + m) time and O(n + m) space. The walk is iterative, so a long path does not run into the recursion limit.

Both approaches give the same answer. The walk is the one to write, because its cost does not depend on the order of the edges.
