A forum keeps its posts, its comments and the replies to them in one table, `submissions`. For each post we want the number of comments written directly on it.

Take a small forum with two posts, 7 and 8. Some records are stored twice.

<figure data-figure="meet"></figure>

The hard part is that these records are not all alike. We must decide which of them are posts, which count as comments, and which only say the same thing again.

## Distinct posts, each matched to its distinct comments

### Step 1: let the posts decide the rows

A comment on a post carries that post's id in `parent_id`. So the first idea is to group the comments by `parent_id` and count each group.

<figure data-figure="by-parent"></figure>

The count for post 7 is right, which hides two mistakes. Comment 31 is in the list, and post 8 is not. Both come from one cause: the comments decided which rows appear. We need to start from a list of the posts.

### Step 2: list each item once

Now each post must find its comments. The posts and the comments sit in the same table, so we join the table to itself: post records on one side, comment records on the other.

<figure data-figure="doubled"></figure>

A join makes one row for every pair that matches. A repeated post therefore repeats all its comments, and a repeated comment adds more on top.

We remove the repeats before joining. `DISTINCT` keeps one copy of each row, so we make a list of posts and a list of comments.

<figure data-figure="once-each"></figure>

`DISTINCT` looks only at the columns we select. `record_id` differs on every record, so selecting it would keep the repeats.

### Step 3: keep the post with no comments

With the two lists ready, we match each comment to its post. A plain join and a left join treat post 8 differently.

<figure data-figure="match"></figure>

The left join starts from the posts, so all of them stay. Reply 40 needs no special test: its parent is comment 31, and 31 is not in the list of posts.

### Step 4: count the comments, not the rows

`GROUP BY p.post_id` turns each post's rows into one row. What we count inside it matters for post 8.

<figure data-figure="count"></figure>

So we write `COUNT(c.item_id)`. It gives 0 for post 8 with no extra work.

### The whole query

The two lists come first, each with its own name. Then the left join, the grouping and the count give one row for each post.

```sql
WITH posts AS (
  SELECT DISTINCT item_id AS post_id
  FROM submissions
  WHERE parent_id IS NULL
),
comments AS (
  SELECT DISTINCT item_id, parent_id
  FROM submissions
  WHERE parent_id IS NOT NULL
)
SELECT p.post_id AS post_id,
       COUNT(c.item_id) AS comment_count
FROM posts p
LEFT JOIN comments c ON c.parent_id = p.post_id
GROUP BY p.post_id
ORDER BY p.post_id;
```

You may also see the raw records joined and then counted with `COUNT(DISTINCT c.item_id)`. That is correct too, because the count drops the repeats at the end. It builds every repeated pair first, so it does more work when many records repeat.

### In the interview

Say first which records are posts, and that every post gets a row, even with no comments. Then say what a repeated record means: the same item, counted once.

Test five small tables by hand:

- a post with no comments
- a post stored twice
- a comment stored twice
- a reply to a comment
- an empty table, which gives no rows

The NULLs matter in two places. `parent_id IS NULL` finds the posts, since `parent_id = NULL` is never true. The left join makes the other NULL, and the count skips it.

The query scans the table twice, once for each list, and removes repeats by sorting or hashing. The join then matches each comment to its post. An index on `(parent_id, item_id)` helps both lists: the records with no parent sit together in it, and so do the comments of each post.

At mid level, keep the empty post and count each comment once. At senior level, also explain why repeats on both sides multiply, and why a reply needs no filter of its own.

### Check yourself

1. In step 1, why is comment 31 in the result, and why is post 8 not?
2. In step 2, how do two records of a post and three of its comments become six rows?
3. In step 2, what would `DISTINCT` do if we also selected `record_id`?
4. In step 3, why does reply 40 match nothing?
5. In step 4, how many rows does post 8 have after the join, and why is its count 0?

## Count the comments for each post in a subquery

Another way is to go through the posts and ask one small question for each: how many different comments have this post as their parent?

<figure data-figure="per-post"></figure>

The inner query uses `p.item_id`, the post being looked at, so it is called a correlated subquery. The posts still come from a distinct list. The inner count needs its own `DISTINCT`, because it reads the raw records.

```sql
SELECT p.item_id AS post_id,
       (SELECT COUNT(DISTINCT c.item_id)
        FROM submissions c
        WHERE c.parent_id = p.item_id) AS comment_count
FROM (SELECT DISTINCT item_id FROM submissions WHERE parent_id IS NULL) p
ORDER BY p.item_id;
```

It is shorter and has no join to get wrong. Without an index on `parent_id`, though, the subquery may scan the whole table once for each post. It wins when that index exists and you want only a few posts, such as one page of them.
