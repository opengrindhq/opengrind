## Pattern

Counting with a hash map, then one scan of the counts that also settles the tie.

## Key insight

Each edge raises the indegree of one node, the one it ends at. So a single pass over the edges gives every indegree, and only then do we compare names.

## Questions that lead there

1. Show `question`. Pick any node. How do you find its indegree by eye?
2. Which nodes can't be the answer, however small their names are?
3. How would you solve it with no extra memory? Show `recount`, then step through it.
4. Which rows of that picture were a waste? How many checks is that for 100,000 edges?
5. Read just one edge. Which indegrees does it change, and by how much?
6. So what could you keep while you read the edges once? Show `tally`, then step through it.
7. The counts are final. What two things are left to find?
8. Three nodes share the top count. Which one wins, and does it matter which you meet first? Show `pick`, then step through it.
9. Why is it safe that `a` has no count at all?

## Traps

- **Keeping the first node to reach the top.** Ask: "If the edges came in another order, would your answer change?" Let them run `first-to-max-trap`.
- **Comparing names by length.** Ask which of "aa" and "b" comes first in a dictionary. Let them run `prefix-names`.
- **Counting both ends of an edge.** Ask what an edge does to the node it starts at. Let them run `example-4`, where "a" starts three edges and ends none.

## Prerequisites

- A hash map: add a key, read its value, go through its entries.
- Comparing two strings character by character.
