You have the names and scores of some students, in two lists of the same length. The student at place `i` is called `names[i]` and scored `scores[i]`.

<figure data-figure="question"></figure>

Return the names of the students whose score is above 80, in the order they appear in `names`. A score of exactly 80 is not above 80. If nobody scored above 80, return an empty list.

## Constraints

- `0 <= names.length == scores.length <= 10^5`
- `0 <= scores[i] <= 100`
- Each name is a non-empty string of at most 20 characters.
- No two names are the same.
