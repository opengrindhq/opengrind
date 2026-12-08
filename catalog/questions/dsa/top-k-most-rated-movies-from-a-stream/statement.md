Build a class `TopMovies` that tracks movie ratings as they arrive.

The class is created with a number `k`. Each call to `rate(movie)` records one rating for that movie and returns nothing. Each call to `top()` returns up to `k` movie names with the most ratings so far. A movie with no ratings never appears.

Order the list by number of ratings, highest first. Movies with the same number of ratings are ordered by name in ascending order (plain character order, so digits come before letters). If fewer than `k` movies have been rated, return all of them. `top()` may be called at any time, including before any rating, and it does not change the ratings.

## Constraints

- `1 <= k <= 100`
- At most 100,000 calls in total, counting both `rate` and `top`.
- Each movie name has between 1 and 20 characters, using only lowercase letters and digits.
