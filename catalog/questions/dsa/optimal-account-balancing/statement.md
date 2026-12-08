Several people have paid each other money. Each entry `[giver, receiver, amount]` in `transactions` means that person `giver` paid `amount` dollars to person `receiver`. People are numbered from 0 to 11.

A person's net balance is the money they received minus the money they paid. A balance above zero means they are owed money, and a balance below zero means they owe money.

Anyone can pay anyone else. Each payment moves a positive whole number of dollars from one person to another, and you choose the amounts. Return the fewest payments that bring every person's net balance to zero.

## Constraints

- `1 <= transactions.length <= 8`
- `transactions[i]` has exactly three numbers: `[giver, receiver, amount]`
- `0 <= giver, receiver < 12` and `giver != receiver`
- `1 <= amount <= 100`
