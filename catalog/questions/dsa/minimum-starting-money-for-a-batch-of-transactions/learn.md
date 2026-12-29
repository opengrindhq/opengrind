## Pattern

Greedy by an exchange argument: find the hardest order without trying them all, then add up what it asks for in one pass.

## Key insight

A transaction is hardest to do after every other loss and before any gain. Its cost is its own loss plus the part its cashback covers. So the start must hold all the losses once, plus the largest covered part.

## Questions that lead there

1. Show `question`. Do both orders of these two transactions need the same start?
2. How would you find a safe start with no cleverness at all? Show `every-order`, then step through it.
3. In that picture, what does each transaction ask for, and from which two numbers?
4. Which order needs the most? Where do the loss and the gain stand in it?
5. How many orders are there for 12 transactions?
6. Pick one transaction. What would you do before it to make it as hard as possible? What would you leave for later? Show `hardest-moment` at its start.
7. Step through `hardest-moment`. Why is the blue part shorter for a transaction that loses money itself?
8. Split a cost of 5 with cashback 4. How much never comes back, and how much does?
9. Move that lost part over to the blue boxes. What is now the same in every row?
10. So which two numbers do we need to keep? Show `loss-and-cover`, then step through it.
11. Why do the losses add up, while a cover is only ever replaced by a larger one?

## Traps

- **Choosing the easiest order.** The start must work for every order, not one we like. Let them run `example-1`: the easiest order needs 4, and the answer is 5.
- **Walking only the order given.** Ask who decides the order. Let them run `example-2`.
- **Adding the largest cost on top of all the losses.** Ask whether that transaction's own loss is counted already. Let them run `cost-trap`.
- **Letting a gain cancel a loss.** Ask what happens if the gain comes last. Let them run `gain-then-loss`.
- **Adding only the losses.** Ask whether a transaction that loses nothing still needs money on hand. Let them run `single-equal`.
- **A 32-bit total.** Ask how large the losses get with 100,000 transactions of a billion each. Let them run `big-expensive`.

## Prerequisites

- A running total, and the largest value seen so far.
- Saying why swapping two items in an order can only make it easier or harder.
