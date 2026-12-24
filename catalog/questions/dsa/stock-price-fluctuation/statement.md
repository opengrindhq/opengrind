You are tracking the price of one stock. Each record has a timestamp and the price at that time. Records can arrive in any order of time. A record can also be a correction: if its timestamp already has a price, the new price replaces the old one.

Design a `StockPrice` class with these methods:

- `StockPrice()` starts with no records.
- `void update(int timestamp, int price)` records the price at that timestamp, or corrects it.
- `int current()` returns the price at the latest timestamp recorded so far.
- `int maximum()` returns the highest price among the current records.
- `int minimum()` returns the lowest price among the current records.

A replaced price no longer counts for any answer.

A test's first call makes the `StockPrice`. Then it calls its methods in order and checks what each call returns. The picture below shows the calls of the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= timestamp, price <= 10^9`
- At most `10^5` calls in total are made to `update`, `current`, `maximum` and `minimum`.
- `current`, `maximum` and `minimum` are only called after at least one `update`.
