## Pattern

One search from every node, each with its own marks.

## Key insight

Mark a node the moment an arrow first finds it, and it is counted once however many paths lead to it. Each start asks a new question, so each start gets clean marks.

## Questions that lead there

1. Show `question`. Which nodes can node 3 get to? Does it count itself?
2. How would you find everything node 0 reaches, by hand?
3. Two arrows lead to node 2. How do you make sure it is counted once?
4. Nodes 1 and 2 lead to each other. What stops you from going round for ever?
5. Show `count-once`, then step through the first search. When is a node marked, and when is it counted?
6. How do you know a search is finished?
7. Now do the same for the next start. What must you forget from the search before? Show `each-start`, then step through it.
8. What would the counts be if you kept the marks? Decide first, then show `stale-marks` and step through it.
9. Node 0 leads to node 1, with count 2, and node 3, with count 3. Why isn't node 0's count 1 + 2 + 3?
10. How many steps is it for 1,000 nodes and 1,000 edges?

## Traps

- **Keeping the marks between searches.** Ask: "Node 1 was marked by the first search. What does its own search do?" Let them run `cycle`.
- **Marking a node only when it is taken out.** Ask what a second edge to a waiting node does. Let them run `duplicates`.
- **Storing one edge per node.** A later edge from the same node replaces an earlier one. Let them run `duplicates`.
- **Forgetting that a node reaches itself.** Ask for the count of a node with no edges out. Let them run `two-node-edge`.
- **Following edges both ways.** Ask whether the last node of a chain reaches the first. Let them run `reverse-chain`.
- **Adding up the neighbours' counts.** Ask what happens in a cycle, where each count needs the other. Let them run `cycle`.

## Prerequisites

- Storing a graph as a list of outgoing edges for each node.
- A queue: the first item put in is the first taken out.
- A list of true and false values, one for each node.
