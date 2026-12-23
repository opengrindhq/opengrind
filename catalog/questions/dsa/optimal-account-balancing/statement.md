A group of people have paid each other money. Each entry `[giver, receiver, amount]` in `transactions` means that person `giver` paid `amount` dollars to person `receiver`. People are numbered from 0 to 11.

A person's net balance is the money they received minus the money they paid. Above zero, they owe that much back. Below zero, they are owed that much. The aim is to bring every net balance to zero.

Anyone can pay anyone else. Each new payment moves a positive whole number of dollars from one person to another, and you choose the amounts.

Return the fewest new payments that bring every net balance to zero. If every balance is zero already, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= transactions.length <= 8`
- `transactions[i]` has exactly three numbers: `[giver, receiver, amount]`
- `0 <= giver, receiver < 12` and `giver != receiver`
- `1 <= amount <= 100`
- The same two people can appear in more than one entry.
