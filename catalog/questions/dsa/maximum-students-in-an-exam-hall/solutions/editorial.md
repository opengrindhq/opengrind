## Keep one total for each row pattern

A student in one row rules out seats in the row behind. So the best way to fill a row depends on a row you haven't filled yet.

We could try every way to fill the whole hall. But each seat is taken or empty, so 64 good seats give 2⁶⁴ ways. That is far too many.

We could fill the rows from front to back, seating as many as we can in each. The picture below tries that on the fourth example. Watch what the front row's choice does to the row behind.

<figure data-figure="leftmost-first"></figure>

The middle and right seats looked equal, and the rule picked the wrong one. In the front row alone, nothing shows which is better. So we shouldn't pick yet.

### One row has few patterns

Call each way to fill one row a pattern. Three seats have eight patterns, and eight seats have 256. A pattern fits in one number, with one bit for each seat. A number used this way is called a bitmask.

Many patterns are never allowed, because two students sit side by side. One shift finds them. `mask >> 1` moves every student one seat to the left. If a moved student lands on a taken seat, those two were neighbours.

The picture below checks all eight patterns. Watch for a moved student landing on a taken seat.

<figure data-figure="row-patterns"></figure>

Five patterns are left. With eight seats, 55 are left.

### What the next row needs to know

A student only limits seats beside them and in the rows next to theirs. So the row behind needs two things from the front: which pattern the last row took, and how many students sit there so far. How the earlier rows were filled makes no difference.

If two plans end in the same pattern, the one with more students is at least as good from there on. So we keep one total for each pattern of the last row, the largest.

To fill in a new row, take each pattern that uses only good seats. Shift it one seat each way: `(cur << 1) | (cur >> 1)`. Those are the seats that must stay empty in front. Among the front patterns that leave them empty, take the largest total and add this row's students.

The picture below fills these totals on the same example. Watch the orange totals: they belong to the patterns that may sit in front.

<figure data-figure="row-by-row"></figure>

The front row's tie between middle and right stayed open. The back row settled it. Its two students rule out the middle seat's total, and the right seat's total leads to 3.

Keeping the best total for each state like this is dynamic programming. With a bitmask as the state, it is called bitmask DP.

### Why nothing is missed

Take any legal way to fill the hall. Each of its rows is one of the patterns, and each neighbouring pair of rows passes the shift check. So the table follows that plan row by row, and its total is never lower. Every total also comes from a real plan, so it is never too high.

The seat straight in front is not in the shifted pattern, so it stays free. If you rule it out too, a single column of four good seats gives 2. The answer is 4.

### Cost

For `n` seats there are at most `2ⁿ` patterns. Each row compares every pattern with every pattern in front, which is `4ⁿ` pairs. Over `m` rows that is O(m × 4ⁿ) time. The real count is far smaller: with eight seats, 55 × 55 = 3,025 pairs a row.

Only the last row's totals are kept, so the space is O(2ⁿ).
