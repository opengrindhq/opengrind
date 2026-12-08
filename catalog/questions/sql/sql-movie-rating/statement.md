A film society keeps three tables. Each row of `members` is one member, and `member_name` is their name. No name appears twice. Each row of `films` is one film, and `film_title` is its title. No title appears twice. Each row of `scores` is one score a member gave a film. `stars` is a whole number from 1 to 5, and `scored_on` is the day the score was given, as text such as '2026-02-03'. No column in any table is ever NULL. A member may have given no scores, and a film may have no scores. A member can score the same film more than once.

Return two things.

First, the member who gave the most scores. Count all of a member's scores, whatever their date. If two members have the same count, return the one whose name comes first in alphabetical order.

Second, the film with the best February average. Use only scores dated in February of any year. For each film, average the `stars` of those scores. A film with no February scores has no average and is not considered. The best average is the highest one. If two films have the same average, return the one whose title comes first in alphabetical order. Compare averages exactly, without rounding.

If there are no scores at all, return nothing. If there are scores but none in February, return only the member.

## Output

One column, `pick`, with one row holding the member's name and one row holding the film's title. The rows can come in any order.
