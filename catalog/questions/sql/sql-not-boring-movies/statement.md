A film club keeps one row for each film in `film_catalog`. `film_id` is unique. `title` and `rating` are never NULL. `rating` is a score out of ten, and two films can have the same rating. `blurb` is a one-line description. It can be NULL, which means no blurb was written.

Return every film that has an odd `film_id` and whose `blurb` is not exactly the word `boring`:

- Capitals count. A film whose blurb is `Boring` stays in.
- The whole blurb is compared. A film whose blurb is `Not boring at all` stays in.
- A film with a NULL blurb stays in.

Sort by `rating`, highest first. When two films have the same rating, the one with the lower `film_id` comes first.

## Output

Three columns: `film_id`, `title`, `rating`. One row for each film that qualifies, in the order above.
