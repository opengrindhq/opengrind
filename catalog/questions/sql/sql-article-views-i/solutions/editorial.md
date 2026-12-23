A zine keeps its pieces in one table and a log of visits in another. We want the writers who have opened their own work.

The tables below are the example we follow to the end. Each person keeps one colour in every picture.

<figure data-figure="two-tables"></figure>

The hard part is that one visit must match on two things at once: the piece that was opened, and the person who opened it.

## Join each visit to its piece on the same person

### Matching the person alone lets writer 2 in

The first idea is often short: list a writer whose id appears among the readers. It checks that the writer has opened something.

Here is that test on our rows.

<figure data-figure="person-only"></figure>

Writer 2 read a piece by writer 1 and never opened their own. The test needs to know who wrote the piece that was opened.

### Pair each visit with its piece

A visit row holds `reader_id` and `piece_id`. The writer is in the other table, on the row with the same `piece_id`. A join, which pairs rows of two tables when a condition holds, brings the two together.

<figure data-figure="match-piece"></figure>

No visit is lost or repeated here. `piece_id` is the primary key of `zine_pieces`, so no two pieces share one.

### Keep the rows where reader and writer match

Reader and writer now sit on the same row, so one comparison settles each visit: `reader_id = writer_id`.

<figure data-figure="same-person"></figure>

We can write this comparison in the `ON` clause, beside the piece match. A visit then has to pass both conditions to make a pair.

Every row left is a real self-visit. The task asks for writers, though, and these rows are visits.

### List each writer once, in order

A writer has one row for each self-visit, so the list can repeat. `DISTINCT` removes repeated rows from the result, and `ORDER BY` sorts what is left.

<figure data-figure="once-each"></figure>

`DISTINCT` does two jobs. It also merges the rows of a writer who opened two different pieces of their own.

### The whole query

```sql
SELECT DISTINCT p.writer_id
FROM zine_pieces p
JOIN zine_visits v ON v.piece_id = p.piece_id AND v.reader_id = p.writer_id
ORDER BY p.writer_id;
```

### In the interview

Say the rule first: a visit counts when its reader wrote the piece it opened. Then say that the visit and the writer are in different tables, so you need the join.

Test it on small tables:

- a writer who opens their own piece twice;
- a writer who opens only another writer's piece;
- a piece that nobody opened;
- no self-visits at all, which must return no rows.

No id here can be NULL. If a `reader_id` could be, for a visitor who is not signed in, that visit would match no writer and drop out by itself.

The query can read each table once and match the rows on `piece_id`. When the log is large, an index on `zine_visits(piece_id, reader_id)` helps: it is a sorted copy of those two columns. The database can look up each piece and its writer there without reading the whole log.

A mid-level answer matches both the piece and the person, removes repeats and sorts. A senior answer also says why the index holds both columns. It can also offer `EXISTS`, which stops at the first self-visit.

### Check yourself

- Why does matching only the person list writer 2?
- Why does the join on `piece_id` give exactly one row for each visit?
- Which rows fail the comparison, and for what reason?
- Name two ways a writer can appear more than once before `DISTINCT`.
- Why is `ORDER BY` still needed after `DISTINCT`?

## Keep writers who have a matching visit

The question can also start from the pieces. For each piece, ask whether its own writer ever opened it. `EXISTS` answers yes as soon as a matching row is found.

<figure data-figure="piece-check"></figure>

```sql
SELECT DISTINCT p.writer_id
FROM zine_pieces p
WHERE EXISTS (SELECT 1 FROM zine_visits v WHERE v.piece_id = p.piece_id AND v.reader_id = p.writer_id)
ORDER BY p.writer_id;
```

Repeated visits to one piece never multiply its row. `DISTINCT` is still needed, because a writer can have opened two of their own pieces, and each piece gives a row.

Both conditions stay inside the subquery. Leave out `v.piece_id = p.piece_id` and writer 2 comes back.

This form is the better choice when popular pieces are opened by their own writers thousands of times: the join makes a row for each self-visit, and with that index this stops at the first one. For a small log the join is as good, and shorter.
