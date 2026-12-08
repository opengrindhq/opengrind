You are given `n` empty slots of a hash table, numbered from 0 to `n - 1`, and a list of non-negative integers `keys`. Insert the keys into the table one at a time, in the order given.

To place a key `x`, let `h = x mod n` be its home slot. Try the slots in this order: `h`, then `(h + 1 * 1) mod n`, then `(h + 2 * 2) mod n`, then `(h + 3 * 3) mod n`, and so on. Place the key in the first slot in that order that is empty.

Stop early if a slot index comes up a second time while placing one key. In that case the key cannot be placed and is skipped.

A key equal to one already in the table is placed like any other key, in its own slot.

Return the final table as a list of `n` values. Slot `k` holds the key stored there, or `-1` if the slot is empty.

## Constraints

- `1 <= n <= 1000`
- `0 <= keys.length <= 1000`
- `0 <= keys[i] <= 10^9`
