## Pattern

Count by parity (even or odd), then check a few small cases with lookups in each node's set of neighbours.

## Key insight

A new edge flips exactly two nodes between even and odd. Two edges have four ends, so at most four odd nodes can be fixed, and only a few placements can do it.

## Questions that lead there

1. Show `question`. Which nodes have an odd number of edges now? What about node 3?
2. With no cleverness at all, how would you find out whether two new edges are enough? Show `every-addition`, then step through it.
3. How many tries is that when 100 nodes have few edges?
4. What does one edge change, and at how many nodes? Show `count-edges`, then step through it.
5. So how many odd nodes can two new edges fix? What does that say about six odd nodes?
6. Two odd nodes with no edge between them: what do you add?
7. Now they are already joined. Where can the two new edges go, and why must they meet? Show `third-node`, then step through it.
8. Can that search fail? Show `no-third-node`.
9. Four odd nodes: how many ends does each one get? How many ways are there to pair them? Show `three-pairings`, then step through it.

## Traps

- **Giving up when the two odd nodes are already joined.** Ask: "Could both new edges go to some other node?" Let them run `adjacent-odd-trap`.
- **Accepting a third node that is joined to one of the two.** Ask which new edge would repeat an old one. Let them run `third-joined-to-one`.
- **Trying only one way to pair four odd nodes.** Ask how many partners the first node could have. Let them run `four-odd-trap`.
- **Pairing four odd nodes without looking for edges already there.** Let them run `example-3`, where every pair is joined.

## Prerequisites

- What a graph's nodes, edges and degrees are.
- Storing each node's neighbours in a set.
