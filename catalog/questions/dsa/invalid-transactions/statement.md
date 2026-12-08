You get a list `transactions` of records. Each record is a string in the form `name,time,amount,city`:

- `name` is the account holder,
- `time` is the minute the transaction happened,
- `amount` is the money moved,
- `city` is where it happened.

A record is suspicious when either:

- its amount is more than 1000, or
- another record has the same name, a different city, and a time at most 60 minutes away from its own time. Exactly 60 minutes counts.

If the same string appears more than once, each copy is judged on its own, and each suspicious copy appears in the answer.

Return the suspicious records. The order of the answer does not matter.

## Constraints

- `1 <= transactions.length <= 1000`
- Each record has the form `name,time,amount,city`.
- `name` and `city` are lowercase letters, from 1 to 10 of them.
- `time` is a whole number from 0 to 1000.
- `amount` is a whole number from 0 to 2000.
