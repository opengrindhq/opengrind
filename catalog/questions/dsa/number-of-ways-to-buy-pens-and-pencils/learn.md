## Pattern

Fix one of two choices, and count the other with one division.

## Key insight

Once the number of pricier items is fixed, the money that is left decides everything. The cheaper item can be bought 0, 1, 2, and so on up to `left // cheaper` times. That is `left // cheaper + 1` pairs, counted in one step. The pricier item has fewer counts to go through, so it is the one to fix.

## Questions that lead there

1. Show `question`. What is the largest number of pens you can buy? And of pencils?
2. Can you buy the largest number of both? What does each pen take away from the pencils?
3. How would you count every pair with no cleverness? Show `every-pair`, then step through the first row.
4. How many steps does that take when both prices are 1 and there is a million to spend?
5. Look at one row of the grid. Is there ever a gap between the pairs that fit? So what is the one thing you need to know about a row?
6. Say you have bought 1 pen. How much is left, and how many pencils does it buy at most?
7. That is at most 2 pencils. Why does the row hold 3 pairs?
8. Show `whole-row`, then step through it. Before the last step, ask what the row adds when nothing is left.
9. Now a pen costs 2 and a pencil 5. Would you give the rows to pens or to pencils? Show `fewer-rows`, then step through it.
10. When should the loop stop? Is spending exactly all the money allowed? Show `spend-all`.

## Traps

- **Stopping before all the money is spent.** Ask: "What if the pens cost exactly what you have?" Let them run `exact-budget-trap`, where a strict test gives 3, not 4.
- **Forgetting to buy none of the cheaper item.** Ask what the count is when neither item can be bought. Let them run `nothing-fits`, where leaving out the plus one gives 0, not 1.
- **Rounding the division up.** Ask: "What can you do with half the price of a pencil?" Let them run `example-2`, where rounding up gives 6, not 5.
- **A 32-bit count.** Let them run `unit-and-two` in C++ or Java, where the answer is about 250 billion.
- **Always looping over the pen, or always over the pencil.** The answer is still right, so no test fails. Ask how many steps `one-costly-pen` takes each way: 2 for pens, 1,000,001 for pencils.

## Prerequisites

- A loop with a running total.
- Division that rounds down.
