## Pattern

Reading a graph as a list of links and asking which nodes nothing points at.

## Key insight

A node that some link points at is always reached from another node, so it never has to be a starting point. Only the nodes that no link points at must be starts. Counting the links into each node finds them in one pass.

## Questions that lead there

1. If you start from node 4 and nothing else, which nodes can you reach?
2. Is there a node that you could reach from somewhere else? Would you need to start from it?
3. Is there a node that nothing points at? Can anything reach it?
4. How can you tell, in one pass over the links, which nodes something points at?
5. Once you have that, which nodes must be starts?

## Traps

- **Looking only at nodes named in a link.** A node with no links at all must still be a start. Let them run `isolated-nodes`.
- **Taking a node out and forgetting it can come back.** Ask what happens to a node after a later link starts from it. Let them run `chain-of-five`.
- **Searching backwards from every node.** It is correct, but it repeats the same walks. Ask how much work the whole graph takes, and let them time it on `max-long-path`.

## Prerequisites

- Lists of pairs, and reading a link as "from one node to another".
- Simple counting with an array indexed by node.
- Following links one step at a time, from a start to every node it reaches.
