## Scan the part of the row for each query

For each query, walk the part of the row it names. Keep a count of plates seen since the last candle. Before the first candle nothing counts, so ignore plates until a candle has been seen. When another candle arrives, add the pending plates to the total and start the count again. Plates after the last candle never reach a candle on their right, so they are dropped. Each query takes time proportional to its length, so with 100,000 queries on a row of 100,000 places the total is O(n * q) time, with O(1) extra space. This is correct, but it is too slow at the limits.

## Use running counts and the nearest candles

Three tables, each built once, answer every query in constant time.

- A running count of plates: how many plates lie before each position.
- The first candle at or after each position.
- The last candle at or before each position.

For a query `[l, r]`, let `a` be the first candle at or after `l` and `b` the last candle at or before `r`. If `a < b`, both candles lie inside the query, and the plates that count are exactly the plates strictly between them. Subtract two running counts to get that number. If `a >= b`, there is no pair of candles, so the answer is 0. The tables take O(n) time and space, and each query takes O(1), so the total is O(n + q).

Walkthrough on `s = "*|**|*||*"` with the query `[2, 6]`. The first candle at or after index 2 is at index 4. The last candle at or before index 6 is at index 6. Between them, index 5 holds a plate, and the running count gives 1. The answer is 1.
