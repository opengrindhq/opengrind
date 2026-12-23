Each row of `regatta_crews` is one crew in a rowing league. `crew_id` is unique. `crew_name` is the crew's name, and two crews may share the same name. Neither column is ever NULL.

Every crew plays every other crew twice: once at home and once away. Each of these matches is a fixture. A crew never plays itself. Two different crews with the same name still play each other.

Return every fixture, with the names of its two crews. If the table has fewer than two crews, return no rows.

## Output

Two columns: `home_crew`, the name of the crew at home, then `away_crew`, the name of the other crew. One row for each fixture, ordered by the home crew's `crew_id` ascending, then by the away crew's `crew_id` ascending.
