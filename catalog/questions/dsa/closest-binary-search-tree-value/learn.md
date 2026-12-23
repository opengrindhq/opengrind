## Pattern

Binary search on a search tree: walk one path down from the root, keeping the closest value seen.

## Key insight

At any node, every value on the side away from the target is farther from the target than the node itself. So measure the node, skip that whole side, and the closest value is always one of the nodes on the walk.

## Questions that lead there

1. Show `question`. The target is 17, and it isn't in the tree. How far away is each of 12 and 22? Which one should be returned?
2. How would you answer with no cleverness at all? Show `every-node`, then step through it.
3. Look at 50 and 60. Once the root, 40, was measured, could either of them have been the answer?
4. At 40, the target is smaller. What do you know about every value to the right of 40? How does its distance compare with 40's?
5. So what can you skip, and where do you go? Show `one-path`, then step through it.
6. At 12 the target is larger. Which side is ruled out now, and why?
7. 30 is farther away than 12. Why did the walk go there at all?
8. The walk ends at 22. Why is the answer 12?
9. What if the target equals a node's value? Can anything on either side do better?
10. How many nodes does the walk measure at most? What is that on a balanced tree, and on a chain of 10,000 nodes?

## Traps

- **Returning the last node reached.** Ask: "Does each step always get you closer?" Let them run `last-node-trap`.
- **Keeping the larger value on a tie.** Ask which of two equally close values the question wants. Let them run `tie-smaller-wins`.
- **Recursion on a chain.** A tree of 10,000 nodes in a line makes the calls 10,000 deep. Ask what a loop would keep instead. Let them run `right-chain-large`.

## Prerequisites

- Search trees: which side holds the smaller values.
- Following a path down a tree with a loop.
- The absolute difference between two numbers.
