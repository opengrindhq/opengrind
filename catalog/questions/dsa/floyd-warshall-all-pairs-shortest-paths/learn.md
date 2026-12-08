## Pattern

Find the shortest trip between every pair of places in a small network, by building up the answer one allowed stop at a time.

## Key insight

Give the towns an order and let them join as stops one at a time. Once a town has had its turn, every entry is the best trip using only the towns that have had their turns. Adding the next town can only make entries shorter, so one full round of turns gives the answer for every pair.

## Questions that lead there

1. For one pair of towns, what is the shortest trip if you may not use any stops at all?
2. Now you may use one stop. Which town would you try, and for how many pairs?
3. If you may use two stops in a row, how is that different from one stop after another?
4. Does the order you let towns become stops change the final table?
5. In your loops, when does a pair's entry get read, and has it been finished?
6. Why can you skip a pair when either road it needs is unknown?

## Traps

- **Reading entries before they are final.** Ask: "When you check towns 0 and 1, have you already found the way through town 2?" Let them run `ordering-trap`.
- **Using only trips of two roads.** Ask: "How many roads does the shortest trip from one end of the chain to the other use?" Let them run `long-chain-trap`.

## Prerequisites

- Two-dimensional lists.
- Nested loops, and what each loop variable stands for.
- Reasoning about trips that stop at intermediate towns.
