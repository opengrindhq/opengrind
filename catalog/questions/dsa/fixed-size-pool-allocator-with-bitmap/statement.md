A pool holds 32 rows, numbered 0 to 31. Rows are given out and released one at a time. At the start, every row is free.

Write a class `PoolAllocator` with these two methods.

- `my_malloc()` gives out the lowest free row. It marks that row as in use and returns its number. If every row is in use, it changes nothing and returns `-1`.
- `my_free(row)` releases a row. If the row was in use, it marks the row as free and returns `true`. If the row was already free, it changes nothing and returns `false`.

The input is a list of calls. The first call creates a new pool. Return one result per call, in order: `null` for the constructor, then what each method returns. How you store the state is up to you.

The first example makes these calls:

<figure data-figure="question"></figure>

## Constraints

- `1 <= number of method calls <= 100000`, not counting the constructor
- `0 <= row <= 31` in every `my_free` call
