## Pattern

Reduce many debts to one net balance for each person, then count what has to be received.

## Key insight

Who owes whom doesn't matter, only what each person gains or loses overall. Everyone above zero must be paid at least their balance. The people below zero owe exactly that much between them, so it is also enough.

## Questions that lead there

1. Show `question`. What does the 5 in the grid say, and which arrow is it?
2. If two people owe each other 9 and 4, how much has to move?
3. Three people owe each other in a loop. Does cancelling two at a time help? Show `pair-by-pair`, then step through it.
4. In that loop, person 1 receives 2 and pays 3. What do they pay overall?
5. So what one number would describe a person's whole position?
6. When you read one debt, whose numbers change, and which way? Show `balances`, then step through it.
7. What do all the balances add up to, and why?
8. Which people must be paid, and at least how much? Show `must-receive`, then step through it.
9. Can the people below zero always cover that total, with no money passed on?

## Traps

- **Adding up every debt.** Ask what has to move when two people owe each other the same amount. Let them run `two-equal-debts`.
- **Cancelling each pair on its own.** Ask what a loop of three debts leaves for each person. Let them run `triangle-loop`.
- **Paying every debt in a loop.** Ask whether a loop of equal debts needs any money at all. Let them run `cycle-of-four`.
- **Adding the size of every balance.** Ask how often one payment is counted when both its ends are added. Let them run `max-single-debt`.

## Prerequisites

- Reading a square grid by rows and by columns.
- Keeping one running total for each person.
