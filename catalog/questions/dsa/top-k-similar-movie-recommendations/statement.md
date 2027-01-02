You are given `similar`, a list of lists. `similar[i]` lists the movies similar to movie `i`, in the order given. Movies are numbered from 0 to `len(similar) - 1`.

Given a `clicked` movie and a number `k`, return up to `k` movies from `similar[clicked]`, in the same order. A list may contain the same movie more than once; repeats are kept as they appear. If that list has fewer than `k` movies, return all of them. If it is empty or `k` is 0, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `1 <= len(similar) <= 10^5`
- `0 <= similar[i][j] < len(similar)` for every movie and every position
- the lists hold at most 200000 movies in total
- `0 <= clicked < len(similar)`
- `0 <= k <= 10^5`
