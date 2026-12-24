## Pattern

Counting the links that end at each node of a graph (its in-degree), and reading the answer from the zeros.

## Key insight

A node that some link ends at never has to be a start: whatever reaches the other end of that link reaches it too. A node that no link ends at can't be reached from anywhere else, so it must be a start. One pass over the links tells the two apart.

## Questions that lead there

1. Show `question`. If you start at node 2 and nowhere else, which nodes do you reach?
2. Which nodes are still not reached? Look at node 5. What could ever reach it?
3. Take just node 3. Do you have to start there? How could you check? Show `walk-back`, then step through it.
4. The walk back from 1 and the walk back from 3 visit some of the same nodes. How much work is that on one chain of 100,000 nodes?
5. When a walk back finds something, how soon does it find the first node? So what is the least you need to know about a node?
6. How could you learn that for every node in one pass over the links? Show `count-links`, then step through it.
7. Which nodes must be starts now? Show `read-counts`, then step through it.
8. Take a crossed-out node and walk backwards from it. Why must the walk end, and where?
9. Could you keep just a set of starts, with no counts? Show `no-counts`, then step through it.

## Traps

- **Taking a node out, then letting a later link put it in.** Ask what happens to a node when a later link leaves it. Let them run `chain-of-five`.
- **Looking only at nodes named in a link.** A node with no links must still be a start. Let them run `isolated-nodes`.
- **Counting the wrong end of each link.** That finds the nodes with no link going out. Let them run `star-out`.
- **Walking backwards from every node.** It is correct, but it repeats the same walks. Let them time it on `max-long-path`.

## Prerequisites

- Reading a list of pairs as links from one node to another.
- Counting with a list indexed by node.
- Following links one at a time from a node.
