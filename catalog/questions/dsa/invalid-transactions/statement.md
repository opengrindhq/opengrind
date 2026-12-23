You get a list `transactions`, in no particular order. Each item is one record, a string `name,time,amount,city`: whose transaction it was, the minute it happened, how much, and where.

A record is suspicious when either of these is true:

- Its amount is more than 1000.
- Another record has the same name and a different city, and their times are at most 60 minutes apart. Exactly 60 counts.

<figure data-figure="question"></figure>

Return every suspicious record, as the same string, in any order. The same string can appear more than once. Each copy is judged on its own, and each suspicious copy is returned.

## Constraints

- `1 <= transactions.length <= 1000`
- `name` and `city` are 1 to 10 lowercase letters.
- `time` is an integer from 0 to 1000.
- `amount` is an integer from 0 to 2000.
