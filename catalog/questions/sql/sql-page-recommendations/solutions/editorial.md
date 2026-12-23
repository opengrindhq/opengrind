A choir keeps its friendships in one table and the pages its singers like in another. For each singer, we want the pages that friends like and the singer does not like yet. Here are both tables, with the wanted pages worked out by hand.

<figure data-figure="two-tables"></figure>

Two things make this hard. A friendship may name its two singers in either order. And one page can come from two friends, or be one the singer already likes.

## Friend pairs in both orders, then filter

### Read each friendship from both ends

The first idea is to take `first_singer` as the singer and `second_singer` as the friend. That loses friends: singer 3 is a friend of singer 1, but their row has 3 first.

The next picture reads the rows that way, then the other way too.

<figure data-figure="friend-list"></figure>

`UNION` puts the rows of two queries together and removes repeats. So a friendship stored both ways gives the same two pairs as one stored once. We put this in a `WITH`, a named query that comes first, and name it `friend_pairs`.

### Join each friend to their pages

Now `friend_pairs` says whose pages to read. We join it to `page_fans` on the friend, not on the singer.

<figure data-figure="pages"></figure>

These are all the pages that friends offer. Some of them should not be in the result.

### Drop the pages the singer already likes

Singer 2 offers page 10 to singer 1, who already likes it. That row should go. We check each row against `page_fans` again, this time for the singer we list for. `NOT EXISTS` is true when the query inside it finds no row.

<figure data-figure="own"></figure>

### Ask about all of the singer's pages at once

It is tempting to do this check with one more join: join the singer's own pages, and keep rows where the two pages differ. The next picture runs that on singer 2, who likes two pages.

<figure data-figure="compare"></figure>

That join fails the other way too. A singer who likes no page has nothing to join to, so they would get no pages at all. `NOT EXISTS` finds no row for them and keeps every page their friends like.

### List each page once

Page 11 comes from two friends of singer 1. The result has no friend column, so the two rows become identical.

<figure data-figure="once"></figure>

`UNION` could not have removed this repeat. It removes repeated pairs of friends, and these are two different friends who like one page.

### The whole query

```sql
WITH friend_pairs AS (
  SELECT first_singer AS singer, second_singer AS friend FROM singer_links
  UNION
  SELECT second_singer, first_singer FROM singer_links
)
SELECT DISTINCT fp.singer AS singer_id, p.page_id AS page_id
FROM friend_pairs fp
JOIN page_fans p ON p.singer_id = fp.friend
WHERE NOT EXISTS (
  SELECT 1 FROM page_fans q WHERE q.singer_id = fp.singer AND q.page_id = p.page_id
)
ORDER BY singer_id, page_id;
```

A singer with no friends is never in `friend_pairs`, so they get no rows without any special rule.

### In the interview

Say first that a friendship can be stored in either order, so you will read the table from both ends. Then name the two clean-ups: pages already liked, and pages that come from two friends.

Test it on small tables:

- a friendship stored only with the other singer first
- the same friendship stored in both orders
- a page that two friends like
- a singer who likes two pages, when a friend likes one of them
- a singer who likes no page, and one with no friends
- no friendships at all, which gives no rows

No column can be `NULL` here, so no row needs a special test for it.

The query reads every friendship twice, once for each direction. Then it looks up each friend's pages. The primary key of `page_fans` starts with `singer_id`, so it serves both that lookup and the check for a liked page. The join makes one row for each page of each friend, so singers with many friends cost the most.

A mid-level answer reads both directions and removes both kinds of unwanted row. A senior answer also says what an index on `singer_links` is for. It helps to list pages for one singer, with one index on each singer column. It saves little when the query lists every singer, because every friendship is read anyway.

### Check yourself

- Which friend does singer 1 lose if you read only `first_singer` as the singer?
- Why is the join to `page_fans` on the friend and not on the singer?
- Why does "the two pages differ" let a liked page through for a singer who likes two pages?
- `UNION` already removes repeats. Why is `DISTINCT` still needed?
- What happens to a singer who has friends but likes no page?

## Set difference against the singer's own pages

Both clean-ups can be one step. The friends' pages are rows of a singer and a page, and so are the rows of `page_fans`. `EXCEPT` returns the rows of the first query that are not in the second, each of them once.

<figure data-figure="except"></figure>

```sql
WITH friend_pairs AS (
  SELECT first_singer AS singer, second_singer AS friend FROM singer_links
  UNION
  SELECT second_singer, first_singer FROM singer_links
)
SELECT fp.singer AS singer_id, p.page_id AS page_id
FROM friend_pairs fp
JOIN page_fans p ON p.singer_id = fp.friend
EXCEPT
SELECT singer_id, page_id FROM page_fans
ORDER BY singer_id, page_id;
```

It is shorter, and there is no `DISTINCT` to forget. It works only while the result has exactly the two columns that `page_fans` has. To also count the friends who like each page, go back to `NOT EXISTS`. That query can group its rows, and `EXCEPT` would compare the count as well.
