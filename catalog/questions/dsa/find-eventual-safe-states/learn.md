## Pattern

Topological sort on the reversed graph: settle the nodes that wait on nothing, and let each one free the nodes that wait on it.

## Key insight

A node is safe exactly when all of its arrows lead to safe nodes. So start from the dead ends and work back, counting down the arrows each node still waits on. Nodes in a loop, or leading into one, never reach zero.

## Questions that lead there

1. Show `question`. Which node can you be sure of without following a single arrow?
2. When can a route go on for ever, if there are only seven nodes?
3. How would you test one node with no cleverness at all? Show `search`, then step through it.
4. Node 3 is not in the loop. Why is it not safe?
5. How many times was node 6 visited? What did the later searches learn that was new?
6. If you already know that 6 is safe, what can you say about 5? And about 4?
7. So when exactly can you be sure of a node that has arrows out?
8. When a node turns out to be safe, which nodes need to hear about it? What does each of them have to remember?
9. Show `settle`, then step through it. Why does 4 not join the queue when 6 is settled?
10. The queue is empty and four nodes are left. What is each of them waiting on?

## Traps

- **Looking one arrow ahead.** Ask what happens on a chain of three arrows. Let them run `one-hop-trap`.
- **Taking a second visit for a loop.** Ask whether two routes that meet at one node go round. Let them run `diamond-trap`.
- **A node that points at itself.** Ask what its count can ever drop to. Let them run `self-loop-then-sink`.
- **Only the loop's own nodes are unsafe.** Ask about a node that leads into a loop. Let them run `tail-into-loop`.
- **Returning nodes in the order they settled.** Ask what order the answer needs. Let them run `example-4`.

## Prerequisites

- A graph kept as a list of arrows for each node, and building the list of nodes that point at each one.
- A queue: the first in is the first out.
- Depth-first search: follow one route to its end, then back up.
