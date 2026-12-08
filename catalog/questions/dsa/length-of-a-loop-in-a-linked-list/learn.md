## Pattern

Two walkers down the list at different speeds. If they ever meet, the list loops, and the loop's size is found by walking around it once.

## Key insight

Inside a loop, the faster walker closes the gap between them by one node each step, so the two must meet. At the meeting point the loop lies ahead of you on every side; walking once around and counting the nodes gives its length.

## Questions that lead there

1. If the list never ends, what does walking it forever look like? How could you spot that you are going round?
2. What does a repeated node tell you that a repeated value does not?
3. Suppose you remember the step number of every node you visit. What would you compare when you reach a node again?
4. Now try two walkers. One moves a node per step and the other two. What is the gap between them after each step inside the loop?
5. Once they meet, where else could they meet? How many steps does it take to get back to the same node?

## Traps

- **Counting repeated values.** Ask: "Can two different nodes hold the same value without the list looping?" Let them run `repeated-values-trap`.
- **Returning the steps to the meeting point.** Ask: "How many steps did the walkers take before they met, and where does the loop start?" Let them run `long-tail-trap`.

## Prerequisites

- Following `next` links through a linked list.
- Comparing node identity, not just values.
