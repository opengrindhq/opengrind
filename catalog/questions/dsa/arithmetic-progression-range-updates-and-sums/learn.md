## Pattern

Store each range update as changes at its two ends (a difference array), and add the changes up in Fenwick trees, also called binary indexed trees.

## Key insight

An update gives each cell its own position plus one constant, `val - l`. So it needs only two changes: one at `l` that starts it, and the opposite one at `r + 1` that cancels it. To total a change up to `x`, count it from position 0, then take away the positions before it. What we multiply by depends only on `x`, and what we take away depends only on the change. So four sums over the changes are enough, and each sits in a Fenwick tree.

## Questions that lead there

1. Show `question`. What does the update add to each of its three cells? Why is it not one number?
2. What is the plainest way to answer? Show `every-cell`, then step through it. How many cells can one call touch?
3. What does that cost for 100,000 calls over 100,000 cells?
4. Show `two-ends` with only what the update adds. Compare each amount with the cell's position. What stays the same?
5. Show the two parts. If you may write only at the ends of the range, what do you store at the first cell?
6. Show the change at the first cell. What goes wrong at position 5, and what would fix it? Show the change that cancels it.
7. A range sum is one total minus another. Which two totals does `range_sum(2, 3)` need?
8. Show `count-from-zero`. Why is it easier to count from position 0 and then take some away?
9. Which part depends on how far we sum, and which only on where the change is?
10. So which sums over the changes must we keep? Show `one-total`, then step through it.
11. Changes keep arriving between the sums. What goes wrong with plain running totals?
12. Show `kept-sums`, then step through it. Which blocks does an update change, and which does a sum read?
13. What if every cell got the same `val`? Show `same-amount`, then step through it.

## Traps

- **Adding the same amount to every cell.** Ask: "What do the first and last cells of this update get?" Let them run `offset-trap`.
- **Skipping an update when val is 0.** The amount still goes up by one at each cell. Ask: "What does the second cell get?" Let them run `pair-zero-value`.
- **Forgetting the change that cancels.** Every cell past the range then keeps getting an amount. Ask: "What stops the update after position r?" Let them run `mixed-small`.
- **Cancelling at r instead of r + 1.** The last cell of the range then gets nothing. Ask: "Should position r still get its amount?" Let them run `example-1`.

## Prerequisites

- Prefix sums, and how a range is one total minus another.
- A Fenwick tree: adding at one position and summing up to a position.
- The sum of the numbers from 1 to x, which is x(x + 1)/2.
