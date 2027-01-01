## Slide a window for each query

One query is a counting job we can do in a single pass. The hard part is 100,000 queries over the same string.

Take one query. We could test every substring inside it, but one fact saves most of that work. Cutting a character off a valid substring never adds a zero or a one, so the shorter one is valid too.

So for a fixed start, the valid ends form one unbroken stretch. It begins at the start itself and stops at some furthest end.

When the start moves right by one, that furthest end never moves left. We can keep one stretch of the string, called a window, and slide it. Grow its right side while it stays valid, count the ends, then drop the character at the start.

The picture below runs two queries on the fourth example. Each cell of the grid is a substring: its row is the start, its column the end. Watch what the second query does.

<figure data-figure="each-query"></figure>

Each query is counted correctly, and its window crosses its part only once. But the second query worked out three rows that the first had already settled. With `n` characters and `q` queries, the time is O(q × n). That can be about 10 billion steps. Beyond the answers, we keep only a few counts, so the space is O(1).

## Furthest reach, then prefix sums

The furthest end of a start depends on the string, not on the query. So find it once for every start, and let all the queries share it.

Call it the start's reach. The same window finds it, now over the whole string. Watch how each row after the first begins with the pink cells it gets for free.

<figure data-figure="reach"></figure>

Now a query is a region of that grid: rows `left` to `right`, and no column past `right`. Its starts come in two kinds, and because reach never falls, they don't mix:

- **Starts that stop before `right`.** All their valid substrings lie inside the query, so each adds its whole row. Keep running totals of the rows, called prefix sums, and one subtraction gives the sum of any stretch of rows.
- **Starts that reach `right` or beyond.** Every end up to `right` is valid. With `m` such starts, the rows have m, m − 1, … 1 cells, which is `m × (m + 1) / 2`.

One thing is left: where the second kind begins. Reach never falls, so binary search finds the first start whose reach is at least `right`. If that start lies before the query, use `left` instead.

The picture below first fills the running totals, one row at a time. Then it answers both queries. Green is the full triangle, blue is the rows before it, and crossed-out cells lie outside the query.

<figure data-figure="answer"></figure>

### Why nothing is missed

Every valid substring of a query has one start, and that start is of exactly one kind. In the first kind, no row goes past `right`, so the whole row belongs. In the second, we count exactly the ends from the start to `right`.

### The traps

**Adding whole rows for every start.** A start may reach past the query. On `example-2`, the second query is `11` and its answer is 3. Whole rows give 5.

**Searching the whole string.** The first start that reaches `right` may lie before `left`. On `all-ones`, the second query is `[1, 1]`. Without taking the larger of the two, the answer comes out as −1.

**Asking for both counts to be small.** One small count is enough. On `balanced-trap`, `001` has two zeros but only one `1`, so it counts.

**Using 32-bit answers.** A string of 100,000 zeros has 5,000,050,000 valid substrings. Keep the totals and the answers in 64-bit integers.

### Cost

The window's two sides only move right, so finding every reach takes O(n). The running totals take O(n) too. Each query does one binary search and a little arithmetic, which is O(log n). Together that is O(n + q log n) time. The reaches and the totals take O(n) space.
