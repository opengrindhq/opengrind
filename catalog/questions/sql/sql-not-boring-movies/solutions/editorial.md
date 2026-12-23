A film club has one table of films. We want the films with an odd id whose blurb is not exactly the word `boring`, with the highest rating first.

<figure data-figure="wanted"></figure>

The hard part is the blurb test. It must be right for the word itself, for `Boring` with a capital, for a longer blurb that holds the word, and for no blurb at all.

## Odd id, blurb not boring, rating then id

There is one table, so the work is in `WHERE`, which picks the rows, and `ORDER BY`, which sorts them. We add one test at a time, on the same five films.

### Keep the odd ids

An odd number leaves 1 when you divide it by 2. The `%` operator gives that remainder.

<figure data-figure="odd-ids"></figure>

Harbour has the best rating in the table, but the id rule comes from the question, so it goes.

### Compare the blurb exactly

Next, the blurb must not be the word `boring`. Two tests come to mind: `NOT LIKE`, which compares text with a pattern, and `<>`, which means "not equal". Here they are on the three odd films that have a blurb.

<figure data-figure="capitals"></figure>

The question says that `Boring` is a different word, so we use `<>`. Capitals depend on the database, though. MySQL's usual settings treat `Boring` and `boring` as equal even with `<>`, so check yours.

### Keep the films with no blurb

We left out one odd film: Tin Soldier, which has no blurb. No blurb is not the word `boring`, so the film belongs in the result. Here is what `<>` does with it.

<figure data-figure="no-blurb"></figure>

Nothing warns you about the lost film. The query runs, and the result is one row short.

### Put brackets round the blurb tests

Now we join the odd-id test to the two blurb tests. `AND` needs both of its sides to be true, and `OR` needs only one.

<figure data-figure="brackets"></figure>

Here the brackets change the result. When a `WHERE` holds both `AND` and `OR`, always write them, so a reader can see which tests go together.

### Sort, and settle the ties

The right films are here. The last rule is their order: highest rating first, and the lower id first when two ratings are equal.

<figure data-figure="order"></figure>

With `rating DESC` alone, the database may return the two tied films either way round. The second column is what fixes the order.

Here is the whole query.

```sql
SELECT film_id, title, rating
FROM film_catalog
WHERE film_id % 2 = 1
  AND (blurb IS NULL OR blurb <> 'boring')
ORDER BY rating DESC, film_id;
```

### In the interview

Say the rules back first, and ask the two questions that change the query. Do capitals matter? Does a film with no blurb stay? Then write the odd-id test, the blurb tests in brackets, and the two sort columns.

Test it on a few small rows:

- `boring`, `Boring`, `Not boring at all` and a `NULL` blurb;
- an even id with a good blurb;
- two films with the same rating;
- a table where no film passes, which must return no rows.

The query reads every film once, then sorts the ones that pass. An index on `film_id` can't jump to the odd ids, because they are spread through the whole index. About half the films are odd and few blurbs are the word, so most of those odd films come back. An index would save little here.

At mid level, keep the film with no blurb and get the brackets right. At senior level, also say what the test gives for `NULL` and why `WHERE` drops it. You can then offer one test in place of two: `blurb IS DISTINCT FROM 'boring'`, which counts `NULL` as different from the word. PostgreSQL and newer versions of SQLite have it, but not every database does.

### Check yourself

1. What does `film_id % 2` give for an even id, and for an odd one?
2. Why does `NOT LIKE 'boring'` lose Lantern in SQLite?
3. What does `blurb <> 'boring'` give for Tin Soldier, and what does `WHERE` do with that?
4. Which film slips in without the brackets, and which test lets it in?
5. Which two films tie, and what puts them in order?
