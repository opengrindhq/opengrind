## Pattern

Binary lifting. The tree is fixed and the questions are many, so prepare a few sizes of jump for every node, then build each climb out of them.

## Key insight

Any k is a sum of different powers of two. And a jump of one size is two jumps of half that size, so every row of jumps comes cheaply from the row before it.

## Questions that lead there

1. Show `question`. Where does each question end up? What should the third one return?
2. How would you answer one question with no cleverness at all? Show `climb`, then step through it.
3. What did the second question repeat? What does that cost with 50,000 questions on a chain of 50,000 nodes?
4. The tree never changes. What could you work out before the first question?
5. Could you store the answer for every node and every k? How many entries is that?
6. You know where every node lands after 1 step. How do you find where it lands after 2? And then after 4?
7. Show `doubling`, then step through it. Before each row, ask for one cell of it.
8. Which of the sizes 1, 2 and 4 add up to 5? To 3? Where have you seen that split before?
9. Show `jumps`, then step through it. Before each step, ask whether the digit gives a jump, and which cell to read.
10. How many jumps can one question need when k is 50,000?
11. What if you filled one node's cells for every size before moving to the next node? Show `label-order`, then step through it.

## Traps

- **Treating the root as out of reach.** Ask: "When k equals the depth of the node, where are you standing?" Let them run `two-nodes`.
- **Filling one node at a time.** Ask: "Is the cell you read already filled?" Let them run `reversed-chain`.
- **Jumping on from -1.** Ask what the next jump reads when the climb has passed the root and k still has digits left. Let them run `past-root-more-bits`.
- **Keeping one row too few.** Ask which sizes a k of 4 needs. Let them run `reversed-chain`.

## Prerequisites

- Rooted trees and the parent array.
- Binary numbers: 5 is 101, which means 4 + 1.
- Filling a table one row at a time.
