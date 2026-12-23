A streaming service keeps a catalog of films and a log of showings.

Each row of `film_catalog` is one film, with a unique `film_id`. Two films can share a `film_title`. A film suits children only when its `family_flag` is exactly the capital letter `Y`. Any other value, such as `y` or a `Y` with spaces around it, means it does not, and so does `NULL`.

Each row of `play_log` is one showing of the film `film_id`, which is always in the catalog. `played_at` is text: a day, such as `2026-03-07`, or a day and a time, such as `2026-03-07 20:15:00`.

Return the titles of the films that suit children and had at least one showing in March 2026. Every showing from 1 March to 31 March counts, at any time of day.

## Output

One column, `film_title`. Each title appears once, even if the film had many showings or two of the films share the title. The rows can come in any order.
