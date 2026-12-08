Build a class `Fancy` that keeps a sequence of whole numbers. It must support appending a value, adding a number to every value, multiplying every value, and reading one value by its position.

- `Fancy()` starts with an empty sequence.
- `append(val)` adds `val` to the end of the sequence.
- `add_all(inc)` adds `inc` to every value already in the sequence. Values appended later are not changed by it.
- `mult_all(m)` multiplies every value already in the sequence by `m`. Values appended later are not changed by it.
- `get_index(idx)` returns the value at position `idx`, counting from 0, reduced modulo `10^9 + 7`. If `idx` is at least the length of the sequence, it returns -1.

## Constraints

- `1 <= val, inc, m <= 100`
- `0 <= idx <= 10^5`
- At most `10^5` method calls are made in total.
