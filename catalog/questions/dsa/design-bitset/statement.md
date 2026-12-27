A bitset is a row of `size` bits, numbered from `0` to `size - 1`. Each bit is 0 or 1, and every bit starts at 0.

Write the class `Bitset`:

- `Bitset(size)` makes a bitset of `size` bits, all 0.
- `fix(idx)` sets bit `idx` to 1. If it is already 1, nothing changes.
- `unfix(idx)` sets bit `idx` to 0. If it is already 0, nothing changes.
- `flip()` swaps every bit: each 0 becomes 1 and each 1 becomes 0.
- `all()` returns true if every bit is 1, and false otherwise.
- `one()` returns true if at least one bit is 1, and false otherwise.
- `count()` returns how many bits are 1.
- `to_string()` returns the bits as a string of `0` and `1` characters, starting from bit 0. For example, `01010` has ones at bits 1 and 3.

`fix`, `unfix` and `flip` return nothing.

<figure data-figure="question"></figure>

## Constraints

- `1 <= size <= 10^5`
- `0 <= idx <= size - 1`
- At most `10^5` calls are made in total, across all methods.
- At least one call is made to `all`, `one`, `count` or `to_string`.
- At most `5` calls are made to `to_string`.
