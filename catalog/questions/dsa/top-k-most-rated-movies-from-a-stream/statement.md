Build a class `TopMovies` that counts movie ratings as they arrive and reports the most rated movies.

- `TopMovies(k)` starts with no ratings. `k` is the most movies one answer may hold.
- `rate(movie)` records one rating for `movie`. It returns nothing.
- `top()` returns the names of the `k` movies with the most ratings so far. If fewer than `k` movies have been rated, it returns all of them. With no ratings yet, it returns an empty list.

Put the movie with the most ratings first. Movies with the same number of ratings go in dictionary order of their names, with digits before letters. So `"1917"` comes before `"alien"`, and `"a"` before `"ab"`.

A rating has no score: only the number of ratings matters. Calling `top()` does not change any count.

The picture shows the first example: the calls the test makes, in order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= k <= 100`
- At most `100,000` calls in total to `rate` and `top`.
- Each movie name has 1 to 20 characters, all lowercase English letters or digits.
