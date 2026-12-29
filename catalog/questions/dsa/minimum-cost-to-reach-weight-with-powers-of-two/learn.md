## Pattern

Dynamic programming over the weight to reach, with items that can be reused: an unbounded knapsack.

## Key insight

Some item is bought last. Without it, the rest must reach the weight minus that item, or nothing if the item covers it all. So each weight needs only the lowest costs of smaller weights.

## Questions that lead there

1. Show `question`. What is the cheapest way to reach 1 here? Is it the item of weight 1?
2. Would always buying the best value per unit of weight work? Try to break it.
3. If you try every item first, then every item again, which weights get worked out more than once?
4. Suppose someone told you the lowest cost for every smaller weight. How would you find it for 5?
5. Say the last item weighs 2. What must the items before it reach?
6. What if the last item weighs more than you still need?
7. Which item is last? Show `last-item`, then step through it. Before each step, ask for the three sums.
8. Why is each box read only after it is final?
9. Where in the picture does the same item get bought twice?
10. What changes if each item can be bought once? Show `single-use`, then step through it.

## Traps

- **Buying each item only once.** Two items may weigh too little together. Let them run `one-of-each-trap`.
- **Reaching the weight exactly.** A heavier item that goes past can be cheaper. Let them run `overshoot-wins`.
- **Always buying the best value per unit of weight.** The last copy can be bigger than needed. Let them run `typical-mix`.
- **Filling boxes from right to left.** The boxes read still hold 0. Let them run `example-1`.
- **Letting what is left go below zero.** A heavy item then reads outside the boxes. Let them run `rising-costs`.

## Prerequisites

- Arrays and nested loops.
- Powers of two, and shifting 1 left to get them.
- Building an answer from the answers to smaller versions of the same question.
