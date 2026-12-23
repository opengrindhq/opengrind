A record shop buys and sells crates of vinyl. We want each crate's net: the pounds from its sold moves, minus the pounds from its bought moves.

Take three crates and six moves. CR-60 was bought once and sold once. CR-61 was only ever bought, and CR-62 was only ever sold.

<figure data-figure="meet"></figure>

The subtraction is easy for CR-60. The question is hard because CR-61 has nothing sold to subtract from, and CR-62 has nothing bought to take away. Both must still show a net.

## One signed total per crate

### Step 1: one group for each crate

The table has one row for each move, and we want one row for each crate. `GROUP BY crate_code` puts a crate's moves into one group, and `SUM` turns each group into one number. The simplest try adds the pounds as they are.

<figure data-figure="added"></figure>

`pounds` is always positive, so the amount alone does not say which way the money went. Only `move_kind` does. The sum has to use it.

### Step 2: two totals, and what goes missing

CR-60's total was wrong because it mixed two directions. So we could total the sold moves and the bought moves apart, then subtract.

A `CASE` picks a value for each row. `CASE WHEN move_kind = 'sold' THEN pounds END` gives the pounds of a sold move. For a bought move it gives NULL, which means no value.

<figure data-figure="two-totals"></figure>

The query works for a crate with both kinds of move and fails for the other two. The cause is having two totals: a crate may have no rows for one of them.

### Step 3: give each move its sign

We don't need two totals. Taking away the bought total is the same as taking away each bought move, one at a time. So each move can carry its own direction: plus for sold, minus for bought.

`CASE WHEN move_kind = 'sold' THEN pounds ELSE -pounds END` does that. The `ELSE` matters: it gives a bought move a number too, instead of NULL.

<figure data-figure="signed"></figure>

A crate is in the result because it has at least one move. Every move now gives a number, so the sum always has something to add. A missing kind adds nothing, which is the zero we wanted.

### Step 4: report the sum

Two small things are left. A loss must stay negative, and the net must have two decimals. The earlier pictures wrote every amount with two decimals; this one starts from the sums as the database holds them.

<figure data-figure="report"></figure>

`ROUND(..., 2)` goes around the finished sum. Round once, at the end. Rounding each move first could lose part of an amount that has more decimals.

### The whole query

`GROUP BY` makes the groups, the `CASE` signs each move, and `SUM` and `ROUND` give the net. `ORDER BY` puts the crates in the order the task asks for.

```sql
SELECT crate_code,
       ROUND(SUM(CASE WHEN move_kind = 'sold' THEN pounds ELSE -pounds END), 2) AS net_pounds
FROM crate_moves
GROUP BY crate_code
ORDER BY crate_code;
```

An empty table has no groups, so the query returns no rows.

### In the interview

Say first what a net is, and what a crate with only one kind of move should show. Then say that one signed sum avoids a missing total.

Test small tables by hand: a crate that was only bought, a crate that was only sold, a crate that made a loss, and an empty table. Add a crate with the same amount twice, since both moves count.

The query reads every move once. The database then sorts or hashes the rows to group them. An index on `crate_moves(crate_code)` gives the rows in crate order. If the index also holds `move_kind` and `pounds`, the query can be answered from the index alone.

At mid level, get the sign right and explain why the two-total version leaves blanks. At senior level, also say what the index saves, and why money is better stored as whole pence or an exact decimal type.

### Check yourself

1. In step 1, why is CR-60's total too high?
2. In step 2, why is CR-61's sold total NULL and not zero?
3. In step 3, why can the signed sum never be NULL for a crate in the result?
4. In step 4, what would a reader of the report believe about CR-61 if losses were cut to zero?

## Two totals per crate, each with a zero for no moves

The two-total idea also works once each missing total becomes zero. This version lists each crate once, then runs two small queries for it, one for each kind of move. `COALESCE(x, 0)` gives `x`, or 0 when `x` is NULL.

<figure data-figure="zeros"></figure>

```sql
SELECT c.crate_code AS crate_code,
       ROUND(COALESCE((SELECT SUM(s.pounds) FROM crate_moves s
                       WHERE s.crate_code = c.crate_code AND s.move_kind = 'sold'), 0)
           - COALESCE((SELECT SUM(b.pounds) FROM crate_moves b
                       WHERE b.crate_code = c.crate_code AND b.move_kind = 'bought'), 0), 2) AS net_pounds
FROM (SELECT DISTINCT crate_code FROM crate_moves) c
ORDER BY c.crate_code;
```

Without an index, each lookup reads the whole table again, so many crates make it slow. An index on `crate_moves(crate_code, move_kind)` lets each lookup go straight to its rows.

The signed sum is the better answer here. Separate lookups fit when sales and purchases live in two different tables, or when you need only a few crates.
