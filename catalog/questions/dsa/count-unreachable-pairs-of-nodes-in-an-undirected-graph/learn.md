## Pattern

Find each connected component with one depth-first search, and multiply its size by the nodes not reached yet.

## Key insight

Nodes that can reach each other miss exactly the same nodes. So one walk settles a whole group: a group of `s` nodes makes `s × left` unreachable pairs with the nodes left. Counting only against the nodes left takes each pair once, when the first of its two groups is found.

## Questions that lead there

1. Show `question`. From node 0, which nodes can you reach, and which do you miss?
2. How would you count the unreachable pairs with no cleverness at all? Show `each-start`, then step through it.
3. At the end of `each-start` there are more blue cells than pairs. Why, and what do you do about it?
4. Compare rows 0, 1 and 4 of `each-start`. Why are they the same?
5. So how many walks does one group need? If it has `s` nodes, how many pairs does it make with the nodes outside?
6. How do you stop the second group from counting the same pairs again? Show `each-group`, then step through it.
7. In `each-group`, what does the crossed cell in row 2, column 0 stand for? When was that pair counted?
8. What happens at node 3, which has no links? Why does it add nothing here, and would it add something if it came first?
9. How often is each node and each link looked at now?

## Traps

- **Leaving out nodes with no links.** Ask which nodes the loop starts from. Let them run `trap-isolated-nodes`.
- **Counting every pair from both sides.** Adding the group's size times every node outside it takes each pair twice. Let them run `all-isolated`.
- **Marking a node only when it comes off the stack.** Ask what a loop of links does to the stack, and to the group's size. Let them run `two-cycles`.
- **A 32-bit total.** Ask how many pairs 100,000 nodes with no links make. In C++ or Java, let them run `large-all-isolated`.

## Prerequisites

- A graph stored as a list of neighbors for each node.
- Depth-first or breadth-first search from one node, with visited marks.
