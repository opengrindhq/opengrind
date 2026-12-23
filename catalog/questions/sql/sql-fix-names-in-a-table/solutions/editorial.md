A choir keeps its members in one table. Everyone typed their own name, so the capitals are all over the place. We return each name with a capital first letter and small letters after it. Every member comes back, in `roster_id` order.

Take four members. One typed ZOE, one typed eli, and one typed Ng. The last has a name of one letter, h.

<figure data-figure="meet"></figure>

The hard part is that one name needs two different changes. Its first letter must go up, and its other letters must go down.

## Capital first letter, lowercase the rest

### Step 1: try the whole name

SQL can change capitals with `UPPER` and `LOWER`. The simplest try is to give one of them the whole name. Here are both, side by side.

<figure data-figure="whole-name"></figure>

`UPPER` is right for the first letter, and `LOWER` is right for the others. So we need both, each on its own part of the name.

### Step 2: cut the name in two

`SUBSTR` takes a piece out of a text. You give it the text, the letter to start at, and how many letters to take. SQL counts letters from 1, not from 0. If you leave out how many, the piece runs to the end.

Two calls cut a name into its first letter and the rest.

<figure data-figure="cut"></figure>

The rest of h is an empty text, which is a text with no letters. It is not NULL, and that matters when we join the pieces: a NULL would turn the whole name into NULL.

### Step 3: change the first letter

Many people stop at the first letter, because it is the one the task names first. The operator `||` joins two texts. So put a capital in front of the rest, just as it was typed.

<figure data-figure="first-only"></figure>

Three names are right, so this query can look finished. ZOE shows what is missing. We can't trust the rest of a name to be small already.

### Step 4: change the rest too

Give the rest to `LOWER` before joining. Compare ZOE's row with the last picture.

<figure data-figure="both"></figure>

The same expression works for every name. There is no special case for a name that is right already, or for a name with one letter.

### Step 5: keep every member

It is tempting to add a `WHERE`. One reason is to skip names that didn't change. Another is to protect the query from very short names. See who goes missing each time.

<figure data-figure="every-row"></figure>

The task asks for the whole roster, so the query has no `WHERE`. The first filter is also awkward to write. Many databases don't let `WHERE` use a column named in the same `SELECT`, so it would need a subquery, a query inside the query.

### The whole query

```sql
SELECT roster_id,
       UPPER(SUBSTR(member_name, 1, 1)) || LOWER(SUBSTR(member_name, 2)) AS tidy_name
FROM choir_roster
ORDER BY roster_id;
```

`AS tidy_name` gives the new column the name the task asks for. Follow each arrow from a stored row to the row that comes back.

<figure data-figure="answer"></figure>

### In the interview

Say first that a name has two parts, and that each part needs its own change. Then ask whether a name can be empty or NULL, and whether names that are right already should come back.

Test these small tables by hand:

- a name in all capitals, which catches a query that changes only the first letter;
- a name with one letter;
- a name that is right already;
- two names that become the same, such as ANA and ana, which must both stay;
- an empty table, which must return no rows.

The query reads each row once and returns every row, so an index on `member_name` can't skip any work. `roster_id` is the primary key, so the database can usually read the rows in that order and skip the sort.

A mid-level answer cuts the name, changes both parts and keeps every row. A senior answer also knows what differs between databases. Some have `INITCAP`, which does this in one call, but it puts a capital on every word. Some join texts with `CONCAT` instead of `||`. A senior answer also asks whether the rule is right for real names, since McKenna would become Mckenna.

### Check yourself

1. In step 1, which name does `UPPER` get right on its own, and why only that one?
2. In step 2, what does the second `SUBSTR` give for h, and why is it good that this is not NULL?
3. In step 3, why do eli and Ng look right while ZOE does not?
4. In step 4, what would the result be if the second piece started at letter 1 instead of letter 2?
5. In step 5, which member does each `WHERE` lose?
