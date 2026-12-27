You are given a list `keys` of non-negative integers. Build a table with one slot for each key. The slots are numbered from `0` to `m - 1`, where `m` is the number of keys. Insert the keys one at a time, in the order they appear in `keys`.

To insert a key, start at the slot `key mod m`, which is the remainder when the key is divided by `m`. If that slot is taken, try the next one. After the last slot, continue from slot `0`. Store the key in the first empty slot you find.

<figure data-figure="question"></figure>

Return the table as a list of `m` values, where entry `i` is the key stored in slot `i`. A key that appears more than once is stored once for each time it appears, so every slot is filled at the end.

## Constraints

- `1 <= keys.length <= 1000`
- `0 <= keys[i] <= 10^9`
