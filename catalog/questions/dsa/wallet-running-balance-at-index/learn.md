## Pattern

A running total over one pass, stopped at a chosen position. The value it stops on is a prefix sum: the sum of the list from its start through that position.

## Key insight

The balance after a transaction is the last balance plus that transaction. So one number, carried from the front, is right at every position, and we stop right after the index.

## Questions that lead there

1. Show `question`. What does the wallet hold before anything happens?
2. What does it hold after the first transaction? And after the second?
3. How did you get the second balance? Did you need to start again from 0?
4. So which number has to be kept from one step to the next?
5. Show `carried`, then step through it. What does the bracket tell you at every step?
6. At the last step, why is the transaction at the index counted, and why are the later ones crossed out?
7. What should happen when the balance falls below zero? Show `floored`, then step through it.
8. That version goes wrong at the first transaction. Why does it never recover?
9. Could any solution skip a transaction before the index?

## Traps

- **Keeping the balance at zero or above.** Ask: "If you owe 5 and then add 12, what do you have?" Let them run `all-debits`.
- **Stopping one short.** Ask: "Has the transaction at the index been applied yet?" Let them run `last-of-many`.
- **Returning 0 for index 0.** Ask what the wallet holds right after its very first transaction. Let them run `first-of-many`.
- **Adding the whole list.** Ask which transactions have not happened yet. Let them run `all-credits`.
- **Returning the transaction instead of the balance.** Ask whether that number is a change or what the wallet holds. Let them run `back-to-zero`.

## Prerequisites

- A single loop over a list, and where it stops.
- Keeping a value in a variable from one loop step to the next.
- Adding positive and negative integers.
