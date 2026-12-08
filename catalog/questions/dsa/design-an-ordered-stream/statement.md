You are given a stream of `n` pairs `(idKey, value)`. The ids are the whole numbers from `1` to `n`, each used exactly once, and they can arrive in any order. Each `value` is a string of five lowercase letters.

Build an ordered stream that hands values back in id order. Each time a pair is inserted, the stream returns the run of values that are now ready to go out, which starts at the next id it is waiting for. That run can be empty. Joining every returned run together, in order, gives the values sorted by id.

Implement the `OrderedStream` class:

- `OrderedStream(int n)` creates a stream that will take `n` values.
- `insert(int idKey, String value)` stores the pair, then returns the list of values ready to go out. The list may be empty.

## Constraints

- `1 <= n <= 1000`
- `1 <= idKey <= n`
- Each `value` has exactly five lowercase letters.
- No two calls to `insert` use the same `idKey`.
- `insert` is called exactly `n` times.
