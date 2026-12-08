You are given a list of movies. Each movie lists the actors who appeared in it.

Two actors are one step apart when they appear in the same movie. Names are compared exactly, so case and spaces matter.

Given the movies and two actors `a` and `b`, return true if `b` can be reached from `a` in at most 6 steps, and false otherwise. An actor is 0 steps from themselves, so `a` equal to `b` gives true. An actor who is in no movie is connected only to themselves.

## Constraints

- `1 <= movies.length <= 10^4`
- each movie lists from 1 to 100 actors, and all movies together list at most 10^5 actors
- each actor name, and `a` and `b`, is 1 to 20 characters long
