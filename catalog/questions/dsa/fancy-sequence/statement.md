Build a class `Fancy` that keeps a sequence of integers. Some calls change every value in it at once.

- `Fancy()` starts with an empty sequence.
- `append(val)` puts `val` at the end.
- `add_all(inc)` adds `inc` to every value now in the sequence.
- `mult_all(m)` multiplies every value now in the sequence by `m`.
- `get_index(idx)` returns the value at position `idx`, counting from 0, modulo `10^9 + 7`. If there is no such position, it returns `-1`.

A change never affects values appended after it.

<figure data-figure="question"></figure>

## Constraints

- `1 <= val, inc, m <= 100`
- `0 <= idx <= 10^5`
- At most `10^5` method calls are made in total.
