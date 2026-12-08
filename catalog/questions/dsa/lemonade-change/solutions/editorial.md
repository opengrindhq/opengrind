## Spend a ten before three fives

Only $5 and $10 bills can be handed back as change, so the till needs just two counts: how many $5s and how many $10s it holds.

- A $5 bill is kept, so the count of fives goes up.
- A $10 bill needs $5 back. Give one five, keep the ten: the fives go down by one and the tens go up by one. If there is no five, the answer is `false`.
- A $20 bill needs $15 back. If the till holds a $10 and a $5, pay with those two. Otherwise pay with three $5s. If neither works, the answer is `false`.

Why pay with a $10 when you can? Paying with the $10 leaves two more $5s in the till than paying with three $5s does. Two spare $5s can always do the work of a $10 later, because a $10 is only ever used together with a $5 to pay back a $20. So the choice that keeps the extra fives is never worse.

Take `bills = [5, 10, 5, 5, 20]`:

| Bill | Action | Fives in till | Tens in till |
|---|---|---|---|
| 5 | keep it | 1 | 0 |
| 10 | pay back one $5 | 0 | 1 |
| 5 | keep it | 1 | 1 |
| 5 | keep it | 2 | 1 |
| 20 | pay back a $10 and a $5 | 1 | 0 |

Every customer was paid back, so the answer is `true`.

Each bill is handled with a fixed amount of work, so the time is O(n). Only two counts are stored, so the space is O(1).
