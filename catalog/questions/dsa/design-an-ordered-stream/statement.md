You are given a stream of `n` pairs `(idKey, value)`. The ids are the whole numbers from `1` to `n`. Each id is used exactly once, and the pairs can arrive in any order. Two ids can carry the same value.

Build a stream that hands the values back in id order. Each insert returns the values that can go out now. Their ids form a run that starts at the smallest id that has not gone out, and ends before the first id that has not arrived. If that smallest id has not arrived, the list is empty.

Each value goes out exactly once. Joining all the returned lists, in order, gives the values sorted by id.

Implement the `OrderedStream` class:

- `OrderedStream(int n)` creates a stream that will take `n` values.
- `insert(int idKey, String value)` stores the pair, then returns the list of values that go out now, in id order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 1000`
- `1 <= idKey <= n`
- Each `value` has exactly five lowercase letters.
- No two calls to `insert` use the same `idKey`.
- `insert` is called exactly `n` times.
