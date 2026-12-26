## Read every rule again for each number

Every number needs a row and a column at once, and two lists of rules pull on it. But a row rule never mentions a column, and a column rule never mentions a row. So settle the rows first, as if the columns did not exist, then the columns.

Each list then asks for one thing: an order of the numbers. Draw each rule `[a, b]` as an arrow from `a` to `b`. In the order, `a` must come before `b`.

The simplest way builds an order one number at a time. A number waits while an arrow reaches it from a number not yet taken. Read every rule to find who waits, then take the smallest number that is free. Do it again until all are taken.

<figure data-figure="rescan"></figure>

If every number left waits, no order exists, and the answer is an empty list.

Each round reads the whole list again to take one number. With `n` rules in a list, that is O(k × (n + k)) time. For 400 numbers and 10,000 rules, it is about four million steps a list. That passes here, but most of it repeats old work. The space is O(k), for who is taken and who waits.

## Count what each number waits on

Taking a number changes things only for the numbers its arrows reach. So keep a count for each number: how many arrows still reach it. Taking a number lowers only those counts, and a count of zero means free.

Free numbers wait in a queue. Watch the counts below: two numbers become free in the first step, with no rule read again.

<figure data-figure="take"></figure>

This is a topological sort, and doing it from counts is Kahn's algorithm. A rule that appears twice is two arrows. It is counted twice and crossed off twice, so it does no harm.

### From two orders to the grid

A number's place in the row order is its row. Its place in the column order is its column. The queue's column order differs from the one the rounds built. Both keep the rules, so both give a valid grid.

<figure data-figure="place"></figure>

### Why it works

A number is taken only after everything it waited on. So each rule's first number comes earlier in that order, which means higher or further left. No two numbers share a row or a column, so no cell is asked for twice.

Suppose some numbers are never taken. Each one waits on another that was never taken. Follow those waits back and you must meet a number twice, because there are only `k` of them. That is a loop: a number would have to sit above itself, or left of itself. So no grid exists.

### The traps

Two row rules can contradict each other, as in the third example. The order then comes out short.

<figure data-figure="stuck"></figure>

Compare each length with `k`, and check both lists. Adding the numbers never taken anyway builds a grid that breaks a rule.

The other trap is using one order for both. Take the row rule `[1, 2]` and the column rules `[3, 2]` and `[2, 1]`.

<figure data-figure="one-order"></figure>

A grid does exist here. The column rules need their own order, 3, 2, 1.

### Cost

Let `n` and `m` be the numbers of row and column rules. Each number joins each queue at most once, and each arrow is crossed off at most once. That is O(k + n + m) time for the orders. The grid has k² cells to fill with zeros, so the total is O(k² + n + m). The counts, arrows and queue take O(k + n + m) space, and the grid itself takes O(k²).
