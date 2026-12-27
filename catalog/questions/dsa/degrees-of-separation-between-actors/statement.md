You are given a list of movies. Each movie lists the actors who appeared in it.

Two actors are one step apart when they appear in the same movie. Given two actors `a` and `b`, return `true` if you can get from `a` to `b` in at most 6 steps, and `false` otherwise.

<figure data-figure="question"></figure>

- An actor is 0 steps from themselves. If `a` and `b` are the same, return `true`.
- `a` or `b` may be in no movie. They are then connected only to themselves.
- Names are compared exactly, so upper case, lower case and spaces matter.
- A movie may list the same actor more than once. The repeat changes nothing.

## Constraints

- `1 <= movies.length <= 10^4`
- Each movie lists from 1 to 100 actors, and all movies together list at most `10^5`.
- Each name in `movies`, and `a` and `b`, is 1 to 20 characters long.
