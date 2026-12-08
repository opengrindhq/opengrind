Movies are numbered from 0 to n - 1. Movie i has a rating, ratings[i].

Similar-movie links arrive one at a time. A link between movies a and b puts them in the same group. Two movies share a group when a chain of links joins them. Links are never removed, so groups only grow.

Create the index with RecommendationIndex(ratings). It starts with no links.

add_similarity(a, b) adds a link between movies a and b. It returns true if the link joined two different groups, and false if both movies were already in the same group.

recommend(movie, k) returns up to k other movies from the same group as movie, best first. Movies are ordered by rating, highest first, and then by movie number, smallest first when ratings tie. The movie itself is never included. If its group has fewer than k other movies, return all of them.

Calls are made in the given order, and each call sees all links added before it.

## Constraints

- 1 <= n <= 100000, where n is the number of movies
- 0 <= ratings[i] <= 10^9
- 1 <= k <= 10
- 0 <= a, b, movie < n
- There are at most 100000 calls to add_similarity and recommend in total
