## Track the smallest value you cannot make

Every value below some number `missing` can already be made from the list and any patches so far. Start with `missing = 1`. Walk the sorted list in order. If the next number is at most `missing`, it extends the range: every value up to `missing + number - 1` is now possible, so `missing` grows by that number. If the next number is bigger, or the list has run out, nothing in the list can fill the gap at `missing`. Patch by adding `missing` itself. Every value up to `2 * missing - 1` is then possible, so `missing` doubles. Stop once `missing` is above `n`.

A patch `p` no bigger than `missing` extends the range only to `missing - 1 + p`, which is least when `p` is small. A patch bigger than `missing` leaves the gap open. So the gap itself is always the best patch: it extends the range the most without leaving the gap open. Since `missing` doubles on each patch, there are at most about 31 patches for any `n` below 2³¹.

This is O(m + log n) time, where m is the length of the list, and O(1) space. Use a 64-bit integer for `missing`, since it can pass 2³¹.

On the first example, `nums = [1, 4, 10]`, `n = 12`:

| Missing | Next number | Action | Range covered after |
|---|---|---|---|
| 1 | 1 | use 1 | 1 |
| 2 | 4 | 4 is too big: patch 2 | 1 to 3 |
| 4 | 4 | use 4 | 1 to 7 |
| 8 | 10 | 10 is too big: patch 8 | 1 to 15 |
| 16 | none | 16 is above 12: stop | |

Two patches were added, so the answer is 2.
