You are given an empty hash table with `n` slots, numbered from `0` to `n - 1`, and a list `keys` of non-negative integers. Insert the keys one at a time, in the order given.

To insert a key `x`, start at its home slot `h = x mod n`, the remainder when `x` is divided by `n`. Try the slots in this order:

- `h`
- `(h + 1 * 1) mod n`
- `(h + 2 * 2) mod n`
- `(h + 3 * 3) mod n`, and so on.

Store the key in the first of these slots that is empty. If a slot comes up a second time for the same key, stop there and skip the key, even if other slots are still empty.

<figure data-figure="question"></figure>

Return the final table as a list of `n` values, where entry `k` is the key stored in slot `k`, or `-1` if that slot is empty.

A key equal to one already in the table is inserted like any other, into a slot of its own. There may be no keys at all, or more keys than slots.

## Constraints

- `1 <= n <= 1000`
- `0 <= keys.length <= 1000`
- `0 <= keys[i] <= 10^9`
