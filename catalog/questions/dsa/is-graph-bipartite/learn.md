## Pattern

Colour the nodes with two colours, one neighbour at a time, and stop at the first link whose ends clash.

## Key insight

Once a node has a colour, every neighbour is forced to the other one, and so is everything reached from it. So a single walk from a node settles its whole piece. The graph splits into two groups exactly when no walk ever meets a link between two nodes of the same colour.

## Questions that lead there

1. If node 0 is in group A, which group must each of its neighbours be in?
2. Follow that rule from a neighbour. Where does it force the nodes two steps away?
3. What does a link between two nodes that were both forced into group A tell you?
4. A network can have several pieces. What do you do with a piece that node 0 never reaches?
5. Could you check every split of the nodes instead? How many splits are there for 100 nodes?
6. How often does each link get looked at in one walk?

## Traps

- **Using the numbers.** Ask: "Node 0 and node 2 are both even. Can a link join them in a bipartite network?" Let them run `numbering-trap`.
- **Looking at one piece only.** Ask: "What does a walk from node 0 see if node 0 has no links?" Let them run `far-triangle`.

## Prerequisites

- Breadth-first search with a queue.
- Adjacency lists for a graph.
