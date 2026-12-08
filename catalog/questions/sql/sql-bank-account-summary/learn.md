## Pattern

Totals per group taken from two sides of a relation, then combined back onto every item, including items with no matches.

## Key insight

Total what each wallet received and what it sent as two separate totals. Start from the full wallet list so every wallet stays, and treat a missing total as zero before adding or subtracting.

## Questions that lead there

1. In the example, how many rows should the answer have, and why?
2. Suppose a wallet has no transfers at all. Which rows would a query that starts from the transfers table keep for it?
3. Suppose a wallet only sends money. What does a sum over the money it received give, and what happens if you add that to its balance?
4. For Pat in the example, what is the total received and the total sent, and how do they combine with the opening credit?
5. Two wallets share the name Sam. Should the totals be taken per name or per wallet?
6. Which totals do you need to compare with zero, and at what point do you round before you compare?
7. If a wallet's balance is exactly zero, which rule in the statement decides its flag?

## Traps

- **Dropping idle wallets.** They join the wallet list to transfers and lose any wallet with no rows. Ask: Dee has no transfers. How many rows does Dee give after that join? Run `idle-wallets`.
- **Empty side as NULL.** They add a total that does not exist for a one-sided wallet, and the balance goes blank. Ask: Bo only receives. What is Bo's sent total, and what does adding nothing to a number give? Run `one-sided-user`.
- **Flagging exact zero.** They use zero or below instead of strictly below zero. Ask: Eli ends at exactly nothing. Does the statement flag that? Run `exact-zero`.
- **Grouping by name.** They total by holder_name, so two wallets become one. Ask: Are the two Sams one wallet or two? Run `repeated-name`.

## Prerequisites

- Summing amounts per group with GROUP BY.
- Joining two derived tables on a shared column.
- Replacing a NULL with a default value.
- Rounding a number to two decimal places.
