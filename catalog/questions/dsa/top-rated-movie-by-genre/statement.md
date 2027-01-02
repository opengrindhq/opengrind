A lookup for one genre has already returned its movies as two parallel lists. `titles[i]` is the title of one movie and `ratings[i]` is that movie's rating. Every movie in the lists belongs to the genre you asked for.

Return the title of the highest-rated movie. If several movies share the highest rating, return the one whose title comes first in dictionary order, comparing character codes one at a time. Capital letters come before lowercase letters, and a title that is the start of another title comes first.

<figure data-figure="question"></figure>

## Constraints

- `1 <= titles.length == ratings.length <= 100000`
- Each title is 1 to 30 characters long: ASCII letters, digits and single spaces only, with no leading or trailing space.
- Titles may repeat.
- `0 <= ratings[i] <= 100`
