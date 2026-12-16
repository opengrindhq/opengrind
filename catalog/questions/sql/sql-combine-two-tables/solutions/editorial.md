A choir keeps its singers in one table and their addresses in another. We want one list: every singer, with an address beside them where one is on file.

The tables below are the example we follow to the end.

<figure data-figure="two-tables"></figure>

Ada has an address. Bo has none. One address points at a singer who is not in the choir, and one points at nobody. The hard part is deciding which table decides the rows of the list.

## Keep every singer and attach the address

### Match rows on singer_id

A join pairs a row of one table with a row of the other when a condition holds. Here the condition is that both rows carry the same `singer_id`. It goes in the `ON` clause.

In the next picture, a line joins each pair that matches.

<figure data-figure="match-rows"></figure>

Only Ada has a line. No address names Bo, so Bo has no partner. The address for the missing singer has none either. The address with a NULL `singer_id` matches nothing, because NULL is never equal to anything, not even another NULL.

So some rows on both sides find no partner. What the join does with them is the whole question.

### A plain join drops Bo

The join most people write first is a plain `JOIN`, also called an inner join. It keeps a pair only when the condition holds.

Here is that join on the same rows. Bo is tinted because no pair contains Bo.

<figure data-figure="lost-singer"></figure>

The result holds Ada alone. The list is shorter than the choir, and the database raises no error. The rows that pair up are not the rows we want. We want one row for every singer.

### Name the side to keep

A `LEFT JOIN` keeps every row of the table written before the word `JOIN`. Here that is the singers. When a singer has no partner, the database still returns the row and fills the other table's columns with NULL.

The picture shows the answer, one singer at a time.

<figure data-figure="kept"></figure>

Bo is back. Bo's `town` and `state_code` are NULL. In the address table those columns are never NULL, so a NULL here always means that the singer has no address on file. The two stray addresses are gone, since they have no singer on the left to attach to.

This leaves one doubt. Another join might keep the right rows too.

### Compare the four joins

The four joins differ only in which unmatched rows they keep. We run each on the same rows. The picture shows first names only, to keep it narrow.

<figure data-figure="four-joins"></figure>

The inner join keeps no unmatched row. The left join keeps the unmatched singers, so Bo stays. The right join keeps the unmatched addresses instead. Two rows come back with an empty name, and Bo is lost. The full join keeps everything, so it lists Bo and both stray addresses.

Only the left join gives a list of singers and nothing else. Writing the address table first keeps the addresses instead, which is the right join in disguise. Check which table comes first.

### The whole query

```sql
SELECT s.full_name, a.town, a.state_code
FROM choir_singers s
LEFT JOIN singer_addresses a ON a.singer_id = s.singer_id;
```

### In the interview

Say first which table decides the rows: the singers. Then write the join. A candidate who says this before typing rarely meets the plain join's trap.

Test it on small tables:

- a singer with no address;
- an address that points at no singer;
- an address with a NULL `singer_id`;
- no singers at all, which must return nothing.

The query reads each singer once and looks up one address by `singer_id`. An index on `singer_addresses(singer_id)` turns each lookup into a seek. Without it, every lookup may scan the address table.

A mid-level answer reaches the left join and says why the plain join loses Bo. A senior answer also says what the right and full joins would return. It also says what changes if a singer could have two addresses: the join then returns a row for each.

### Check yourself

- Why does the address with a NULL `singer_id` pair with no singer?
- What does the plain join return for Bo, and how would you notice the missing row?
- Which table does a left join keep, and what do the other table's columns hold for an unmatched row?
- If you write the addresses first and keep the word `LEFT`, which rows come back?
- Which of the four joins lists only singers?

## Look up each address for each singer

Instead of joining, ask one question per singer: what is the town of the address with this `singer_id`? A subquery that finds no row returns NULL, so Bo gets blanks with no join at all.

```sql
SELECT s.full_name,
       (SELECT a.town FROM singer_addresses a WHERE a.singer_id = s.singer_id) AS town,
       (SELECT a.state_code FROM singer_addresses a WHERE a.singer_id = s.singer_id) AS state_code
FROM choir_singers s;
```

Only singers are listed, so stray addresses never appear. The cost is one subquery for each column, each searching the address table again. It is also safe only because a singer has at most one address row. With two, most databases raise an error, and SQLite quietly takes one of them. The join is shorter and reads the address table once. It also shows a second address as a second row. Prefer the join, and keep the subquery for one value beside rows you already list.
