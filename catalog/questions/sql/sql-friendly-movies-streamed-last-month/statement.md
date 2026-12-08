A family streaming service keeps a catalog of films and a log of showings.

Each row of `film_catalog` is one film. `film_title` is its name, and two different films can share a name. `family_flag` says whether the film suits children. The flag counts only when it is exactly the capital letter Y. Any other value, including a lower-case y, a value with extra spaces around it, or NULL, means the film is not suitable.

Each row of `play_log` is one showing of a film. `film_id` names the film that was shown, and every `film_id` in the log has a row in `film_catalog`. `played_at` is the moment of the showing, as text. It is either a day such as '2026-03-07' or a day with a time such as '2026-03-07 20:15:00'. A showing with a time still falls on its day.

Return the title of every suitable film that had at least one showing from 1 March 2026 to 31 March 2026, both days included. Showings on 28 February 2026 and on 1 April 2026 do not count. Each title appears once in the result, however many showings the film had in that month. A film with no showing in March 2026 is left out, and so is a film that is not suitable, even if it was shown in March.

## Output

One column, `film_title`, with one row for each title that qualifies. The rows can come in any order.
