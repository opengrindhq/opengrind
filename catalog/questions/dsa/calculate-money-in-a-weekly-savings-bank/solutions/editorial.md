## Add up each day

Go through the days from 1 to n. Day `d` falls in week `w = (d - 1) // 7`, at place `p = (d - 1) % 7` within that week. Its amount is `w + p + 1`: the first day of week `w` puts in `w + 1`, and each later day in the week adds one more.

Add the amounts together. With n at most 1,000, this is fast enough. It is O(n) time and O(1) space.

## Add up the full weeks, then the leftover days

Each full week has the same shape. Its first day is one more than the first day of the week before, and it climbs by one each day. So full week `i` (counting from 0) puts in `i + 1 + (i + 2) + ... + (i + 7)`, which is `7i + 28`.

Split n into full weeks and leftover days:

- Full weeks: `weeks = n // 7`. Their total is `7 × weeks × (weeks - 1) / 2 + 28 × weeks`.
- Leftover days: `days = n % 7`. They start at `weeks + 1` and climb by one, so their total is `days × (weeks + 1) + days × (days - 1) / 2`.

Take n = 15. There are 2 full weeks and 1 leftover day. The full weeks give 7 × 2 × 1 / 2 + 28 × 2 = 7 + 56 = 63. The leftover day starts at 3, so it adds 3. The total is 66, which matches adding up the days: 28 for week one, 35 for days 8 to 14, and 3 for day 15.

This runs in O(1) time and O(1) space.
