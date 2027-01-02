## Pattern

Dynamic programming over the positions, adding the sum bit by bit with a carry.

## Key insight

After some positions are handled, only the picks made, the carry and the ones written so far can affect what comes later. Every split that agrees on those three shares one total.

## Questions that lead there

1. Show `question`. What does one pick of position 1 do to the sum, and what does it do to the product?
2. How would you get the answer with no cleverness at all? Show `every-list`, then step through it.
3. Two lists in that picture are crossed out. What do they have in common?
4. So what do we need to know about a list, if not its order? How many orders does a split of 2 and 1 have?
5. Add up three picks of position 0 in binary. What is written, and what is carried? Show `splits`, then step through it.
6. In the last split, where is the second one of the sum?
7. Say the first two positions are handled. What must you remember to finish the addition?
8. Two splits agree on all of that. Do you need to keep them apart?
9. Show `states`, then step through it. At step 3, why may 24 be added to a row that is already there?
10. Why is each weight divided by a factorial, and what puts the orders back at the end?

## Traps

- **Dropping the last carry.** Ask: "The positions are used up. Is the sum finished?" Let them run `carry-past-end`.
- **Adding each split once.** Ask how many lists use position 0 twice and position 1 once. Let them run `two-positions`.
- **Dividing a remainder.** Plain division by a factorial rounds down and loses value. Let them run `three-equal-ones`, then ask what to multiply by instead.

## Prerequisites

- Adding in binary with a carry.
- Counting the orders of a list with repeats.
- Dividing under a modulus with an inverse.
