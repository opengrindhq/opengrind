## Try every length for each star

A star can take any number of letters. We can't tell how many until we see whether the rest of the pattern fits.

Letters and question marks leave no choice: each one matches the next letter of the text, or the try fails. Only a star has a choice. So let it stop at every place it could, and ask the same question about what is left of both strings.

The picture below runs this on the text `aaa` with the pattern `*a*b`. The answer is no, because there is no `b`. Each cell of the grid is one pair of stops, one for each star.

<figure data-figure="every-stop"></figure>

It never misses a match, because every stop of every star is tried. But look down a column. The `b` is tried at position 3 in three different rows, and it fails for the same reason each time.

With more stars, the choices multiply. For a text of length `n`, a pattern of length `m` and `k` stars, the time is O(m · n^k) in the worst case. A text of 2,000 letters and a pattern with 25 stars would never finish. The space is O(k), one waiting call for each star.

## Greedy with the last star as the fallback

Once a later star is reached, the earlier stars never need to move again.

Suppose the first star took more letters. The second star would then start further right. But it can already stop at any of those later places by taking letters itself. So every lower row of the grid repeats columns the top row has.

The picture below fills the same grid. Watch the lower rows go grey the moment the second star is reached.

<figure data-figure="only-last-star"></figure>

So remember only the last star: where it stands in the pattern, and where in the text it stops. At first it takes nothing. When a later character doesn't match, that star takes one more letter. Then the pattern is tried again from just after the star.

The picture below walks `aacbdd` with `*a?b*d`. Watch the first try of `a?b` fail at position 2. The text pointer goes back to position 1, because the whole piece has to be tried again.

<figure data-figure="last-star"></figure>

### Why it is correct

The walk finds the earliest place for each piece between two stars. An earlier place leaves more text for the rest, so it can never hurt. The last piece must also end where the text ends. That is why reaching the end of the pattern with text left counts as a failed try.

A mismatch before any star has nothing to fall back on, so the answer is no.

Two checks are left once the text runs out. Stars at the end of the pattern can match nothing, so skip them. Without that, `ab` with `ab**` wrongly gives no. Anything else left in the pattern still needs a letter, so the answer is no. That is `aaa` with `*a*b`.

A star must also be able to stop early. If it swallows everything it can, `abab` with `*ab` wrongly gives no.

### Cost

Each star can stop at no more than `n + 1` places, and each stop compares at most the piece that follows it. All the pieces together are no longer than the pattern. So the time is O(n · m) in the worst case. When most tries fail on their first letter, it is close to O(n + m). Only four positions are stored, so the extra space is O(1).

A table with an answer for every pair of positions, which is dynamic programming, also takes O(n · m) time. It needs more space, and it always fills the whole table.
