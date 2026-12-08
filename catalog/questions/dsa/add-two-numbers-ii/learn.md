## Pattern

Column addition done from the wrong end. The digits are in the order you read them, but addition has to start from the other end, so something must hold them in the reverse order.

## Key insight

The carry moves from the ones place toward the front. A stack reverses the digits without touching the lists, so the addition can run from the ones place. Building the answer at its front keeps its digits in the right order.

## Questions that lead there

1. Add 512 and 97 on paper. Which column do you start with, and why?
2. Where does a carry go once it leaves a column?
3. What structure hands you the last digit first, without changing either list?
4. If you put the answer's digits together as you find them, where does each new digit go?
5. What is left over after both stacks are empty, and what does it become?

## Traps

- **Dropping the last carry.** Ask: "What is still in hand when both lists have run out?" Let them run `carry-chain`.
- **Lining the numbers up at the front.** Ask: "Which digit does the last digit of the shorter number line up with?" Let them run `short-front-trap`.

## Prerequisites

- Linked lists: walking a list node by node.
- Addition with carries in decimal.
- Stacks: last in, first out.
