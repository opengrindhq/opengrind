## Pattern

A game that splits into separate smaller games. Give each one a number, then combine the numbers with XOR.

## Key insight

Nobody wants to delete the top node, so only its two sides matter. Alice loses exactly when the two sides are worth the same.

## Questions that lead there

1. Show `question`. What would the tree of order 4 look like?
2. Which node does nobody want to delete? So who wins, in terms of the cuts below it?
3. Does a cut on the left side ever change the right side?
4. Play order 3 yourself. What should Alice cut first? Show `small-game`, then step through it.
5. If the two sides look the same, what can the second player always do?
6. Now take a chain of nodes hanging below a parent. What can one cut leave? What does that remind you of?
7. How would you give a number to a shape that isn't a chain? Show `every-cut`, one cut at a time. Which number is missed?
8. The sides were worth 1 and 2, and the tree is worth 4. Where could 4 come from?
9. What does the node on top add, and why?
10. Which orders do you need before you can work out order 5? Show `values`, then step through it.
11. At the whole tree, why do we stop at the XOR and not add 1?

## Traps

- **Giving order 2 the value 1.** Ask them to draw order 2 and count its nodes. Let them run `order-three`.
- **Adding the two sides instead of using XOR.** Ask what two equal sides should come to. Let them run `order-seven`.
- **Leaving out the 1 for the node on top.** Ask what cutting that node leaves, and whether the sides alone could reach it. Let them run `order-three`.
- **Counting the top of the whole tree.** Its value is never 0, so Alice would always win. Let them run `order-seven`.
- **Forgetting that one node is a tree too.** Ask what Alice can delete there. Let them run `order-one`.

## Prerequisites

- XOR on small numbers, digit by digit in binary.
- Filling a list from smaller answers to larger ones.
- What it means to force a win: a good reply to every move of the other player.
