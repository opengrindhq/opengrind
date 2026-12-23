A film society keeps three tables. Each row of `members` is one member, and no two members have the same `member_name`. Each row of `films` is one film, and no two films have the same `film_title`.

Each row of `scores` is one score that a member gave a film. `stars` is a whole number from 1 to 5. `scored_on` is the day it was given, as text such as '2026-02-03'. A member can score the same film more than once. Some members may have given no scores, and some films may have none. No column is ever NULL.

Find two things:

- **The member who gave the most scores.** Count all their scores, whatever the date. If members tie, take the name that comes first in alphabetical order.
- **The film with the highest average `stars` in February.** Use only scores dated in February, of any year. A film with no February scores is left out. Compare the averages without rounding. If films tie, take the title that comes first in alphabetical order.

If no score is in February, return only the member. If there are no scores at all, return no rows.

## Output

One column, `pick`: one row with the member's name and one row with the film's title, in any order.
