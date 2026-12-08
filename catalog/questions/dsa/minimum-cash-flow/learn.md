## Pattern

Reduce many debts to one balance per person, then count what has to move.

## Key insight

Only each person's overall position matters. A person who must receive 3 in total needs exactly 3 paid into them, however the payments are routed. Every payment into a creditor is money some debtor pays out, so the least money that must move is the total owed to the people who are owed.

## Questions that lead there

1. Take two people who owe each other. How much of those debts is really left?
2. Take three people in a loop. Does every debt in the loop have to be paid in full?
3. Forget who pays whom. For each person, how much comes in and how much goes out?
4. Which people must receive money overall, and how much do they collect in total?
5. Can any plan pay less than that total? Why not?

## Traps

- **Adding up every debt.** Ask what happens when two people owe each other the same amount. Let them run `two-equal-debts`.
- **Cancelling each pair on its own.** Ask what a loop of three debts leaves for each person. Let them run `triangle-loop`.
- **Paying every debt in a loop.** Ask whether a loop of debts needs any money at all. Let them run `cycle-of-four`.

## Prerequisites

- Reading a square grid by rows and by columns.
- Adding and subtracting totals for each person.
