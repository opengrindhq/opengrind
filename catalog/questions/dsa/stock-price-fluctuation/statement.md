You are tracking the price of one stock. Each record has a timestamp and the price at that time. Records do not arrive in time order, and a record can be wrong: a later record with the same timestamp replaces the earlier price for that timestamp.

Design a `StockPrice` class with these methods:

- `StockPrice()` starts with no records.
- `void update(int timestamp, int price)` records the price at that timestamp. If the timestamp already has a price, the new price replaces it.
- `int current()` returns the price at the latest timestamp among the current records.
- `int maximum()` returns the highest price among the current records.
- `int minimum()` returns the lowest price among the current records.

`current`, `maximum` and `minimum` are only called after at least one `update`.

## Constraints

- `1 <= timestamp, price <= 10^9`
- At most `10^5` calls in total are made to `update`, `current`, `maximum` and `minimum`.
- `current`, `maximum` and `minimum` are only called after `update` has been called at least once.
