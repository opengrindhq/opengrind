Manage a fixed pool of 32 rows for allocating and releasing. Each row is 64 bits wide, but you only track whether a row is in use. Think of the state as one 32-bit integer: bit `r` is 1 when row `r` is in use, and 0 when it is free. The tests check only the values your methods return, not how you store the state. At the start, every row is free.

Write a class `PoolAllocator` with these two methods.

- `my_malloc()` gives out the lowest free row. It marks that row in use and returns its number. If every row is in use, it changes nothing and returns `-1`.
- `my_free(row)` releases a row. If the row was in use, it marks the row free and returns `true`. If the row was already free, it changes nothing and returns `false`.

The input is a list of calls. The first call creates a new pool. Return one result per call, in order: `null` for the constructor, then what each method returns.

## Constraints

- `1 <= number of method calls <= 100000`, not counting the constructor
- `0 <= row <= 31` in every `my_free` call
