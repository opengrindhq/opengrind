There are `n` movies, numbered from 0 to `n - 1`. Movie `i` has the rating `ratings[i]`.

Links between similar movies arrive one at a time. Two movies are in the same group when a chain of links joins them. Links are never removed.

Write the class `RecommendationIndex`:

- `RecommendationIndex(ratings)` starts with no links, so every movie is alone in its group.
- `add_similarity(a, b)` links movies `a` and `b`, which may be the same movie. It returns true if they were in different groups, and false if they were already in the same one.
- `recommend(movie, k)` returns the numbers of the best `k` other movies in that movie's group, best first. A higher rating is better. If ratings tie, the smaller number comes first. If the group has fewer than `k` other movies, it returns all of them, so the list can be empty.

A call sees every link added before it.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 100000`, where `n` is the number of movies
- `0 <= ratings[i] <= 10^9`
- `1 <= k <= 10`
- `0 <= a, b, movie < n`
- There are at most 100000 calls to `add_similarity` and `recommend` in total
