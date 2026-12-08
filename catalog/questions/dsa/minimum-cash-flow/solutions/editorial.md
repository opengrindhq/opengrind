## Net each person's position

Each person has one balance: the money they receive minus the money they pay out. Person i pays out money[i][j] to each j, so their total paid out is the sum of row i. They receive money[j][i] from each j, so their total received is the sum of column i. Walk the grid once, subtracting each amount from the payer and adding it to the receiver. That gives every balance in O(n^2) time, with O(n) extra space for the balances.

## Why the positive balances are the answer

A person with a positive balance must receive that much, and everything they receive has to be paid by someone. So the total of all payments is at least the sum of the positive balances. Pairing a debtor with a creditor and paying the smaller of their two remaining balances clears at least one person each step, and reaches exactly that total. So the bound is met.

## Walkthrough

On the first example, money is [[0,5,0,0],[0,0,2,0],[0,0,0,0],[4,0,1,0]]. Person numbers start at 0.

| Person | Received | Paid out | Balance |
|---|---|---|---|
| 0 | 4 (from 3) | 5 (to 1) | -1 |
| 1 | 5 (from 0) | 2 (to 2) | +3 |
| 2 | 3 (from 1 and 3) | 0 | +3 |
| 3 | 0 | 5 (4 to 0, 1 to 2) | -5 |

The positive balances are 3 and 3, so the answer is 6. Persons 0 and 3 pay 6 between them, and persons 1 and 2 collect it.

The work is one pass over N squared amounts: O(n^2) time and O(n) space.
