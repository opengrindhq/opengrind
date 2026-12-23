## Pattern

A hash map from each original node to its copy, filled in one pass and used in a second pass to set the links.

## Key insight

A random link can go ahead, to a node that has no copy yet. Make every copy first and store it under its original node. Then every link is one lookup away.

## Questions that lead there

1. Show `question`. What does the copy of one node need, besides its value?
2. The random link of 9 goes to 4. Where must the random link of 9's copy go, and why not to 4 itself?
3. With the copies kept in list order, how could you find the copy of 4? Show `find-target`, then step through it.
4. How many nodes can those walks look at in all, for a list of n nodes?
5. What could hand you a node's copy in one step, instead of a walk?
6. You are at node 2 and have just made its copy. Its random link goes to 6. Can you set the copy's random link yet?
7. So what should the first pass do, and what should it leave for the second? Show `two-passes`, then step through it, and stop when every node has a copy.
8. Now step through the second pass. What gets looked up at each node?
9. What should a lookup give for a link that is empty?
10. Could the table use each node's value as the key? Show `same-key`, then step through it.

## Traps

- **Keying by value.** Ask: "What happens to the table when two nodes hold the same value?" Let them run `same-values-trap`.
- **Forgetting empty links.** Ask: "What does your lookup return for a node that has no random link?" Let them run `all-null`.

## Prerequisites

- Linked lists, and walking them node by node.
- A hash map whose keys are objects, such as nodes, and not their values.
