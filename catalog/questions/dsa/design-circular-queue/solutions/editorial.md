## Shift a list

Keep the items in a list, oldest first. `en_queue` appends to the list while it holds fewer than `k` items. `de_queue` removes the first item. `front` and `rear` read the two ends, or return -1 when the list is empty.

This is correct and easy to write. Its cost is in `de_queue`: taking the first item off a list moves every other item one place, so removal takes time in proportion to the number of items.

## Fixed slots with a head and a count

Keep `k` slots, a `head` index for the front item, and a `count` of items in use. The items always sit in the slots `head`, `head + 1`, and so on, wrapping past the last slot back to the first. Nothing moves:

- `en_queue` writes to slot `(head + count) mod k`, then adds one to `count`.
- `de_queue` moves `head` forward by one, modulo `k`, then takes one from `count`.
- `front` reads slot `head`, and `rear` reads slot `(head + count - 1) mod k`. Both return -1 when `count` is 0.
- `is_full` is `count == k`, and `is_empty` is `count == 0`.

Walk through `k = 2`: `en_queue(7)` writes slot 0, `en_queue(8)` writes slot 1, and `en_queue(9)` fails because `count` is 2. `front` reads slot 0, which is 7. `de_queue` moves `head` to 1 and `count` to 1. Now `front` reads slot 1, which is 8, and `rear` reads slot `(1 + 1 - 1) mod 2 = 1`, which is 8 too.

Every call is O(1) time, and space is O(k) for the slots.

The limits are small (k up to 1,000 and 3,000 calls), so the list version also passes here. The slots version is the one that stays constant-time at any size.
