A community garden notes who watches whom. We want the gardeners who are watched by another gardener and also watch another gardener, with the number of different watchers.

<figure data-figure="garden"></figure>

Both tests are about one gardener, but the rows for each test point different ways. One set of rows ends at the gardener, and the other set starts there. Here is what we need to know about each gardener.

<figure data-figure="both-tests"></figure>

The hard part is bringing the two sides together without letting the count grow.

## Two watch lists joined to each gardener, then a distinct count

### Find who watches each gardener

Start from `gardeners`, and join the rows of `watches` that point at each one. We call this copy of the table `f`, for followers: the people who watch.

The join has two conditions. The first matches the ids. The second refuses a self row, where both ids are the same gardener.

<figure data-figure="first-join"></figure>

This join is the first test. A gardener nobody else watches has no row, so no filter is needed later. But Sol is still here, and Sol watches nobody else.

### Find whom each gardener watches

For the second test we read `watches` again, as a second copy named `o`, for outgoing. This time the gardener must be the watcher.

<figure data-figure="second-join"></figure>

Now both tests are done, but at a cost. Each row on one side meets every row on the other side for the same gardener. Rio's rows have multiplied.

### Count different watchers

Two things repeat a watcher's name. The same pair can be stored twice, and the second join copies each watcher once for each row on the other side. So a count of rows is too big.

<figure data-figure="count"></figure>

`COUNT(DISTINCT f.watcher_id)` handles both kinds of repeat at once.

### Refuse self rows on both sides

It is easy to write the self-row condition once and forget it in the other join. Here is the finished count with the condition in one join only, and then in both.

<figure data-figure="self-sides"></figure>

### Sort by handle

One thing is left: the order of the rows.

<figure data-figure="sorted"></figure>

Here is the whole query.

```sql
SELECT g.handle, COUNT(DISTINCT f.watcher_id) AS watcher_count
FROM gardeners g
JOIN watches f ON f.watched_id = g.gardener_id AND f.watcher_id <> g.gardener_id
JOIN watches o ON o.watcher_id = g.gardener_id AND o.watched_id <> g.gardener_id
GROUP BY g.gardener_id, g.handle
ORDER BY g.handle;
```

### In the interview

Say first that there are two tests about the same gardener, and that each reads `watches` from a different side. Then ask about self rows and repeated pairs, because both change the answer.

Test it on small tables:

- a pair stored more than once;
- a gardener with several rows on both sides;
- a gardener who is only watched, and one who only watches;
- a gardener whose only row on one side is a self row;
- an empty `watches` table, which must return nothing.

No id is `NULL` here. If one could be, its row would match no condition and drop out of the joins.

An index on `watches(watched_id, watcher_id)` finds the rows that point at a gardener. One on `watches(watcher_id, watched_id)` finds the rows that start there. The larger cost is the multiplying. A gardener with a thousand rows on each side makes a million joined rows before the count.

A mid-level answer gets both joins right and counts different watchers. A senior answer also sees the multiplying, and offers the next approach.

### Check yourself

- Which column of `watches` must equal `gardener_id` in the first join, and which in the second?
- Why does Pia have no row after the first join, although a row points at Pia?
- How many rows does Rio have after both joins, and where does that number come from?
- Why does counting rows go wrong even when no pair is repeated?
- Who comes back if only the first join refuses self rows?
- Why must the query end with a sort?

## Join the watchers, filter with EXISTS, then count distinct watchers

The second test needs only a yes or a no. We don't use the names of the people a gardener watches, so there is no need to join them. `EXISTS` asks whether at least one such row is there, and it can stop at the first one it finds.

<figure data-figure="yes-or-no"></figure>

```sql
SELECT g.handle, COUNT(DISTINCT f.watcher_id) AS watcher_count
FROM gardeners g
JOIN watches f ON f.watched_id = g.gardener_id AND f.watcher_id <> g.gardener_id
WHERE EXISTS (
  SELECT 1 FROM watches o
  WHERE o.watcher_id = g.gardener_id AND o.watched_id <> g.gardener_id
)
GROUP BY g.gardener_id, g.handle
ORDER BY g.handle;
```

It beats the two joins when gardeners have many rows on both sides, because the rows never multiply. The self-row condition is still needed in both places.
