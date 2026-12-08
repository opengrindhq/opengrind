A bitset is a row of `size` bits, numbered from `0` to `size - 1`. Every bit starts at 0. Its string form lists the bits from index 0 upward, so `01010` has ones at indexes 1 and 3.

Implement the class `Bitset`:

- `Bitset(size)` creates a bitset with `size` bits, all 0.
- `fix(idx)` sets bit `idx` to 1. A bit that is already 1 stays 1.
- `unfix(idx)` sets bit `idx` to 0. A bit that is already 0 stays 0.
- `flip()` swaps every bit: each 0 becomes 1 and each 1 becomes 0.
- `all()` returns true when every bit is 1, and false otherwise.
- `one()` returns true when at least one bit is 1, and false otherwise.
- `count()` returns how many bits are 1.
- `to_string()` returns the bits as a string of `0` and `1` characters, starting from index 0.

The methods are called in sequence, so each call sees the changes made by the calls before it.

## Constraints

- `1 <= size <= 10^5`
- `0 <= idx <= size - 1`
- at most `10^5` calls are made in total, across all methods
- at least one call is made to `all`, `one`, `count` or `to_string`
- at most `5` calls are made to `to_string`
