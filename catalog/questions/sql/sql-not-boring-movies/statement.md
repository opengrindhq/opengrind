A film club keeps one row for each film in `film_catalog`. `film_id` is a positive whole number, and no two films share one. `title` and `rating` are never NULL. `rating` is a score out of ten, and two films can have the same rating. `blurb` is a one-line description. It can be NULL, which means no blurb was written.

Return every film that has an odd `film_id` and whose `blurb` is not exactly the word `boring`:

- Capitals count, so the blurb `Boring` is allowed.
- The whole blurb is compared, so `Not boring at all` is allowed.
- A NULL blurb is allowed.

Sort by `rating`, highest first. When two films have the same rating, the one with the lower `film_id` comes first.

## Output

Three columns: `film_id`, `title`, `rating`. One row for each film that qualifies, in the order above.
