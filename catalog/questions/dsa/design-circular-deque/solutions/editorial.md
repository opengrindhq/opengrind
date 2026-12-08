## Shift a list

Keep the items in one list, front first. Add or remove at the front with `insert(0, ...)` and `pop(0)`, and at the rear with `append` and `pop()`. Moving the front shifts the other items, so each call costs O(k) time, with O(k) space. The limits are k up to 1000 and 2000 calls, so the shifting stays small. This is fast enough at these limits. Say so, then ask whether the shifting is needed.

## Fixed slots with a moving front

Keep k slots and two numbers: `head`, the slot of the front item, and `size`. Items never move. Adding at the front moves `head` back one slot, to `(head - 1) % k`, and writes there. Adding at the rear writes to `(head + size) % k`. The rear item sits at `(head + size - 1) % k`. Every call is O(1) time, and the space is O(k).

Walk through example 1 with k = 3:

| Call | head | size | Slots | Returns |
|---|---|---|---|---|
| start | 0 | 0 | _, _, _ | |
| insert_front(7) | 2 | 1 | _, _, 7 | true |
| insert_front(8) | 1 | 2 | _, 8, 7 | true |
| get_rear() | 1 | 2 | _, 8, 7 | 7 |
| insert_last(2) | 1 | 3 | 2, 8, 7 | true |
| insert_last(9) | 1 | 3 | 2, 8, 7 | false |
| get_front() | 1 | 3 | 2, 8, 7 | 8 |
| delete_front() | 2 | 2 | 2, 8, 7 | true |
| get_rear() | 2 | 2 | 2, 8, 7 | 2 |

After delete_front, the rear is at slot (2 + 2 - 1) % 3 = 0, which holds 2. The slot that held 8 is now outside the deque.
