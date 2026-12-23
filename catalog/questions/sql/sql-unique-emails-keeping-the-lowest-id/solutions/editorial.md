A choir keeps a sign-up list, and some singers signed up more than once with the same email. We want one row for each email: the row with the smallest `roster_id`.

<figure data-figure="roster"></figure>

Spotting the copies is easy. The hard part is choosing which copy stays, because several simple rules choose wrong.

## Number the copies of each email and keep the first

### Keep one copy, not none

A first idea is to find the emails that repeat and remove them. `GROUP BY email` with `HAVING COUNT(*) = 1` keeps only the emails that appear once.

<figure data-figure="once-only"></figure>

Ada and Bea are gone from the list. A repeated email must lose its extra rows and keep one, so we need a rule that picks one.

### Let the id choose

It is tempting to keep whichever copy comes first in the table. That is the copy someone typed first.

<figure data-figure="typed-first"></figure>

The question asks for the smallest `roster_id`, and typing order says nothing about it. A table has no order of its own anyway. A query has to name the column that decides.

### Number the copies

Now we compare each row only with the rows that share its email. A window function does this. It gives every row a value worked out from a group of related rows, and it removes none of them.

`PARTITION BY email` makes the groups, and `ORDER BY roster_id` sorts each one. `ROW_NUMBER` then counts the rows in that order.

<figure data-figure="numbered"></figure>

The smallest id of every email now has the number 1. No two rows share a `roster_id`, so there is never a tie for first place.

### Keep number one

We want to filter on that number, but `WHERE` runs before window functions are computed. So we number the rows in a `WITH`, a named query that the next one can read. The filter goes in the second query.

<figure data-figure="first-places"></figure>

An email with one row needs no special case. Its only row is number 1.

### Group by the email, not the name

In that roster each singer had one email, so the name and the email made the same groups. They don't always. Here is another roster, numbered both ways.

<figure data-figure="name-or-email"></figure>

The question says that the email decides what a copy is, so `email` goes in `PARTITION BY`. SQLite compares text exactly, so a capital letter makes a different email. Some databases ignore case by default, so check this in yours.

### Keep a row, don't build one

A shorter query looks right: group by email, then take `MIN(roster_id)` and `MIN(singer_name)`. Try it on the same roster.

<figure data-figure="mixed-row"></figure>

`GROUP BY` answers "what is the smallest id for this email?" It does not bring back the rest of that row. Numbering the rows keeps each one whole.

Here is the whole query.

```sql
WITH ranked AS (
  SELECT roster_id, singer_name, email,
         ROW_NUMBER() OVER (PARTITION BY email ORDER BY roster_id) AS place
  FROM choir_roster
)
SELECT roster_id, singer_name, email
FROM ranked
WHERE place = 1
ORDER BY roster_id;
```

### In the interview

Say two things before you write: the email decides which rows are copies, and the smallest `roster_id` decides which copy stays. Then name `ROW_NUMBER` and say what goes in `PARTITION BY` and what goes in `ORDER BY`.

Test it on small tables. Try an email with three copies typed out of order, two names on one email, one name on two emails, and an empty table. The email is never `NULL` here. If it could be, `PARTITION BY` would put all the `NULL` rows in one group and keep only one of them, so ask what should happen.

The query reads the table once and sorts it by email and id. An index on `(email, roster_id)` holds the rows in that order already, so the database can skip that sort. The result still has to be sorted by `roster_id`.

At mid level, get the two columns the right way round and filter outside the window. At senior level, also explain what the index saves, and how you would stop the copies: a unique constraint on `email`.

### Check yourself

1. Why does `HAVING COUNT(*) = 1` lose Ada completely?
2. Bea's row comes out right when we keep the first copy typed. Why is that luck?
3. What does `PARTITION BY email` do, and what does `ORDER BY roster_id` inside `OVER` do?
4. Why does the filter on the number need a second query?
5. Two people share one email. What goes wrong if you number the rows by name?
6. Why can `MIN(roster_id)` and `MIN(singer_name)` come from different rows?

## Drop any row that has a copy with a smaller id

We can also ask each row one question: does another row have my email and a smaller `roster_id`? If so, this row goes. The smallest copy finds no such row, so it stays. A row with no copy finds none either.

```sql
SELECT r.roster_id, r.singer_name, r.email
FROM choir_roster r
WHERE NOT EXISTS (
  SELECT 1
  FROM choir_roster o
  WHERE o.email = r.email AND o.roster_id < r.roster_id
)
ORDER BY r.roster_id;
```

It works in databases with no window functions, and the same condition turned round fits a `DELETE` that removes the copies for good. It looks for a smaller copy once for every row. With an index on `(email, roster_id)` each look is quick; without one, it can scan the table again for every row.
