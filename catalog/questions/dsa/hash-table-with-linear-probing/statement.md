You are given a list `keys` of non-negative integers. Build a table with one slot for each key. The slots are numbered from `0` to `m - 1`, where `m` is the number of keys. Insert the keys one at a time, in the order they appear in `keys`.

To insert a key, start at the slot `key mod m`, which is the remainder when the key is divided by `m`. If that slot is already taken, try the next slot. After the last slot, keep going from slot `0`. The key goes into the first empty slot found this way.

Return the table as a list of `m` values, where entry `i` is the key stored in slot `i`. Every key takes its own slot, so every slot is filled at the end. A key that appears more than once is stored once for each time it appears.

## Constraints

- `1 <= keys.length <= 1000`
- `0 <= keys[i] <= 10^9`
