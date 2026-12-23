A streaming service has a list of films and a log of showings. We want the titles of films that suit children and were shown in March 2026, each title once.

<figure data-figure="wanted"></figure>

The hard part is the end of the month. The dates are text, and some of them carry a time, so the obvious last day cuts off its own evening.

## Join, filter, and return each title once

### Put each showing next to its film

No single table can answer the question. We join them on `film_id`, the number that both tables use for a film.

<figure data-figure="paired"></figure>

A film that was never shown gets no line, so it has no row. That is what we want here.

### Keep the flag that is exactly Y

A film needs two things: the right flag, and a showing in March. We test the flag first.

<figure data-figure="flag"></figure>

A `Y` with spaces around it is a different text too, so `=` leaves it out. Some other databases ignore capitals even with `=`, so check yours.

### Stop before April, not on the last day

The month looks easy: from 1 March to 31 March. But `played_at` is text, and text is compared one character at a time, from the left. The picture puts the limits in the same list as the showings.

<figure data-figure="last-day"></figure>

The end has to come after every moment of 31 March. The simplest such text is the first day of the next month, left out of the range itself.

<figure data-figure="next-month"></figure>

Dates written year, month, day sort in time order, so comparing them as text is safe. The same end works for any month, whether it has 28 days or 31.

Including the end with `<=` would be wrong here. It would let in a showing stored as plain `2026-04-01`.

### List each title once

The right films are left, but we have a row for each showing. The answer needs a row for each title.

<figure data-figure="once"></figure>

Here is the whole query.

```sql
SELECT DISTINCT c.film_title
FROM film_catalog c
JOIN play_log p ON p.film_id = c.film_id
WHERE c.family_flag = 'Y'
  AND p.played_at >= '2026-03-01'
  AND p.played_at < '2026-04-01';
```

### In the interview

Say first what counts as March: every moment from the start of 1 March until just before 1 April. Then ask if `played_at` can hold a time. That question shows that you have seen the trap.

Test it on small tables:

- a showing late on 31 March, and one on plain 1 April;
- a showing at midnight on 1 March, and one late on the last day of February;
- the flags `y` and `NULL`;
- a film shown many times, and two films with one title;
- a month with no match, which returns no rows.

Without an index, the query reads the whole log. An index on `play_log(played_at, film_id)` lets it read only March. Each showing then finds its film by `film_id`, the primary key.

At mid level, get the end of the month and the repeated titles right. At senior level, also say why the test leaves `played_at` alone. `date(played_at) <= '2026-03-31'` gives the same rows, but a plain index on `played_at` can't serve a test on `date(played_at)`.

### Check yourself

1. Film 1 has two showings. How many rows does the join give it?
2. What does `LIKE 'Y'` do to Mossy Path, and what does `= 'Y'` do?
3. Which sorts first, `2026-03-31` or `2026-03-31 20:15:00`? Which film does that lose?
4. Why is the end `< '2026-04-01'` and not `<=`?
5. What are the two reasons that Otter Tales comes back more than once without `DISTINCT`?

## Check each film for a March showing

We only need to know if a film had a showing in March, not how many. `EXISTS` asks exactly that. It is true when the query inside it finds at least one row.

<figure data-figure="exists"></figure>

```sql
SELECT DISTINCT c.film_title
FROM film_catalog c
WHERE c.family_flag = 'Y'
  AND EXISTS (
    SELECT 1
    FROM play_log p
    WHERE p.film_id = c.film_id
      AND p.played_at >= '2026-03-01'
      AND p.played_at < '2026-04-01'
  );
```

The flag and the two limits are the same as before. `EXISTS` can stop at a film's first match, so it does well when films have many showings each. For that it needs an index on `play_log(film_id, played_at)`. When March is a small part of a long log, the join can start from the dates instead, and read less.
