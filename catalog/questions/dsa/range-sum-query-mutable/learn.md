## Pattern

Partial sums that are cheap to read and cheap to change: a binary indexed tree, also called a Fenwick tree.

## Key insight

Running totals are slow to fix because one number is counted in so many of them. Store sums of blocks whose lengths are powers of two. Then any running total is made of a few blocks, and any number is in only a few. A range is two reads and a subtraction. An update adds the change to the few blocks that hold the number.

## Questions that lead there

1. Show `question`. Why do the two sums need different work, and which number changed between them?
2. What is the plainest way to answer? Show `each-range`, then step through it. Which calls touch many numbers?
3. What does that cost for 30,000 sums over 30,000 numbers?
4. If nothing ever changed, what could you store to answer a sum with one subtraction?
5. Now a number changes. Show `fix-totals`, then step through it. Which totals go wrong, and why all of those?
6. So what do we want from each stored sum? How many of them should one number be in?
7. Show `blocks` up to the numbers each block adds up. Block 6 adds two numbers and block 8 adds eight. What rule gives the length?
8. How would you add up the first 3 numbers from the blocks? Show the blue blocks. Where do you step next, and when do you stop?
9. The number at position 5 changes. Which blocks hold it? Show the orange ones. How do you get from one to the next?
10. How do you get `sum_range(1, 5)` from two such reads? Show `with-blocks`, then step through it.
11. In an update, what exactly do you add to each block? What if you added the new number? Show `add-new-number`, then step through it.
12. How many blocks can one read or one change touch among 30,000 numbers?

## Traps

- **Adding the new number, not the change.** Ask: "Is the old number still counted in that block?" Let them run `revert-update`.
- **The left edge.** With plain running totals, a range from index 0 has no total before it. Ask: "What is the sum of nothing?" Let them run `left-edge`.
- **Stepping from index 0.** Blocks are counted from 1. Ask: "What is the lowest set bit of 0, and where does the step up go?"
- **Forgetting to store the new number.** The next change is worked out from the old one. Let them run `many-updates-one-index`.

## Prerequisites

- Prefix sums, and how a range is one total minus another.
- Binary numbers, and the lowest set bit of a number.
- Writing a class whose methods share fields.
