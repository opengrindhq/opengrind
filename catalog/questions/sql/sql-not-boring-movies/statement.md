A film club keeps one row for each film in `film_catalog`. `film_id` is unique. `title` and `rating` are never NULL. `rating` is a score out of ten, and two films can share a rating. `blurb` is a one-line description. It can be NULL, which means no blurb was written.

Return every film whose `film_id` is odd and whose `blurb` is not the word boring. The word is compared exactly as stored, so a blurb of Boring with a capital B is not the same word, and that film stays in. A film with a NULL blurb stays in too, since its blurb is not the word boring.

Order the films by `rating`, highest first. When two films have the same rating, the one with the lower `film_id` comes first.

## Output

Three columns: `film_id`, `title`, `rating`. One row for each film that qualifies, in the order described above. Every film appears at most once, and the order is fixed, so there is exactly one correct order.
