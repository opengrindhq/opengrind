## Carry the path down

Walk down from the root. At each node, the path so far is the parent's path with an arrow and this node's value added at the end. At a leaf, that path is one answer. Every node builds its own string, so the work is about the length of the path at each node. With at most 100 nodes, this is O(n*h) time and space, where h is the height of the tree.

## Walk once with one shared list

Keep one list of the values on the route from the root to the current node. Going down, add the current value. Coming back up, remove it. At a leaf, join the list with arrows and store the result.

Nothing is copied on the way down, and the list always matches the route you are on. Time is O(n*h), because each leaf joins its list, and the extra space is O(h) for the list.

Both approaches are fine here, since the tree has at most 100 nodes and every route is short. The second one is the tidier of the two, and it is the one to reach for in an interview.

## Walkthrough on example 1

The tree `[4, 2, 7, 1, 3]` has the nodes 4, 2, 7, 1 and 3.

- Add 4. Node 4 has children, so go left.
- Add 2. Node 2 has children, so go left.
- Add 1. It is a leaf, so record `4->2->1`. Remove 1.
- Go right from 2 to 3. It is a leaf, so record `4->2->3`. Remove 3. Remove 2.
- Go right from 4 to 7. It is a leaf, so record `4->7`. Remove 7. Remove 4.

Three leaves give three paths.
