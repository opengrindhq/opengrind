## Pattern

Post-order on a tree: settle both children first, then combine their two answers at the parent.

## Key insight

A 2 or a 3 is an operation, not an answer. A node can be worked out as soon as its two children have answers, and a leaf already has one. So the answers come up from the bottom, and each node is worked out once.

## Questions that lead there

1. Show `question`. Which nodes have an answer you can read straight away?
2. What does the number on the left child of the root tell you, and what does it not tell you?
3. What if we count every number except 0 as true? Show `numbers-as-answers`, then step through it. What went wrong at the AND?
4. So what must be known before an AND or an OR can be worked out?
5. How would you find the answer of a child that is not a leaf? How is that like the question you started with?
6. Where does that chain of questions stop?
7. Show `hand-up`, then step through it. Predict the lower OR, the AND and the root before each step.
8. When the AND is worked out, does it read the two leaves at the very bottom? Why not?
9. How many times is each node worked out? What does that make the time?

## Traps

- **Stopping when the left child is true.** Ask: "For an AND node, can a true left child settle the answer?" Let them run `and-left-true-right-false`.
- **Treating an inner child as true.** Ask what the value 3 on a child tells you about that child's answer. Let them run `inner-node-trap`.
- **Forgetting the leaf case.** Ask what happens when the root has no children. Let them run `lone-false`.
- **Swapping the two operations.** Ask which value means OR. Let them run `or-with-true`.

## Prerequisites

- Binary trees: a node's left and right child.
- A function that calls itself, and uses what the call returns.
- Boolean AND and OR.
