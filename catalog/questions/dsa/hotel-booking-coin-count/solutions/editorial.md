## Count the plus signs

Only a booking earns a coin, and a booking is exactly a query whose sign is `+`. Freeing a room earns nothing. Because the list is valid, every booking is a real booking, so the answer is simply the number of `+` queries. No room needs to be tracked.

Start the count at 0. Look at the first character of each query, and add one when it is `+`. Each query is looked at once, so the time is O(n), where n is the number of queries. Only the counter is stored, so the space is O(1).

Tracing `["+2A", "+2B", "-2A", "+7C", "+2A", "-7C"]`:

| Query | Sign | Coins | Total |
|---|---|---|---|
| +2A | plus | 1 | 1 |
| +2B | plus | 1 | 2 |
| -2A | minus | 0 | 2 |
| +7C | plus | 1 | 3 |
| +2A | plus | 1 | 4 |
| -7C | minus | 0 | 4 |

The answer is 4. The second booking of 2A counts again, because it was freed first.

Two wrong ideas show up often. Counting every query also counts the frees, which earn nothing. Counting distinct rooms forgets that a room booked again earns again. Both are O(n) and both look plausible, but neither gives the right total.
