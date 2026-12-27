## Pattern

One depth-first walk in which each node reports how far back up its part can get. Each time a child finishes, one comparison says whether a component ends there.

## Key insight

The walk goes down into each component by exactly one edge, from the component's highest node. So count those edges. An edge from a node down to a child is one of them when nothing in the child's part gets above that node: the child's low is at least the node's number.

## Questions that lead there

1. Show `question`. Which edges share a cycle? Which edges lie on none?
2. Can two components share a node? Can they share an edge?
3. Add the edges one at a time. When does a new edge close a cycle? Show `add-edges`, then step through it. Before the last edge, ask which letters will change.
4. How much work is that for 10,000 nodes and 10,000 edges?
5. We only need how many components there are. What could we count, if each component had exactly one of it?
6. Walk down from node 1, always to a new node first. Which node of the cycle do you reach first? How many times do you go down from it into the cycle? Show `way-in`, one stage at a time.
7. You are back at a node, and a child is finished. What would the child's part need, for its component to have started higher up?
8. Number the nodes as you reach them. What one number could a node report, to say how far back up its part can get?
9. Show `one-walk`, then step through it. At each new node, ask what its low starts as. Each time a child finishes, ask which two numbers to compare, and whether to count.
10. Child 5 has a low equal to the number of node 3. Does its part get above 3? Do we count?
11. What if the graph is in two pieces?

## Traps

- **Counting only when the low is greater.** Ask where a cycle ends when it comes back exactly to the parent. Let them run `triangle`.
- **Taking the low of a node already reached.** Ask which component that low came from. Let them run `example-1`.
- **Forgetting edges on no cycle.** Ask what a graph with a single edge should return. Let them run `single-edge`.
- **Counting connected pieces.** Ask whether two triangles that share one node are one component. Let them run `example-1`.
- **Counting the nodes that hold the graph together, plus one.** Ask how many components meet at the centre of a star. Let them run `star`.
- **Walking from node 1 only.** Ask what happens to a piece that node 1 can't reach. Let them run `disconnected-parts`.

## Prerequisites

- Graphs stored as a list of neighbours for each node.
- Depth-first search, and the parent and child links it makes.
- What a cycle in a graph is.
