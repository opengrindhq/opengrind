## Pattern

Root a tree given as plain links: walk outward from the root to learn each node's parent, then work from the parents.

## Key insight

A pair doesn't say which end is the parent. Walking outward from the root, the node we came from is the parent. After that, child counts and comparisons are two short passes.

## Questions that lead there

1. Show `question`. Look at the pair 5 and 7. Without the drawing, can you tell which one is the parent?
2. Which node's place do you know for certain? What does that tell you about the pairs it is in?
3. What if you read the whole list again and again, placing what you can? Show `sweeps`, then step through it.
4. Why did the first pair have to be read so many times?
5. When a node has just been placed, which pairs are worth looking at next? How could you find them without reading the whole list?
6. Show `outward`, then step through it. Why is one neighbour crossed out on most turns?
7. Now every node knows its parent. How do you get every child count in one pass?
8. Show `compare`, then step through it. What happens at node 1, where the two counts are equal?
9. Why is the root never checked?

## Traps

- **Taking the first number of a pair as the parent.** Ask what the pair 1, 0 says when node 0 is the root. Let them run `parent-second`.
- **Counting neighbours as children.** Every node but the root has its parent among its neighbours, so its count comes out one too high. Let them run `plain-chain`.
- **Counting ties.** The question asks for more, not at least as many. Let them run `example-2`.
- **Checking the root.** It has no parent. With -1 standing for "no parent", Python quietly reads the last node's count instead. Let them run `two-nodes`.

## Prerequisites

- Lists of neighbours for a graph.
- Visiting every node of a tree or graph once.
