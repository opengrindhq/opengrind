## Try every choice

Without stars, this is easy: compare the text and the pattern one character at a time. The hard part is a star, because nothing says how many letters it should take.

A tempting rule is to let it take all it can. The picture below tries that on `aaa` and `a*a`.

<figure data-figure="greedy"></figure>

So don't guess the number. A star has only two choices at any moment:

- **Skip.** The star is done. Move past the letter and its star, two characters of the pattern.
- **Take.** If the next letter fits, use it up and stay at the same star.

Each choice leaves the same question on a shorter text or a shorter pattern. A plain letter or a dot has no choice: it must fit the next letter, and both move on by one.

Step through the picture below. Each box is one call, holding its place in the text and in the pattern. Watch how the star first tries to take nothing, then one letter, then two.

<figure data-figure="every-choice"></figure>

This is correct, because skipping and taking one more cover every number of letters a star can take. The skip also covers a star that matches nothing. A version that always takes one letter fails on `b` and `a*b`.

When the pattern runs out, check that the text has run out too. Without that check, the pattern `a` would match the text `aa`.

### Why it is slow

With several stars, many paths meet at the same place. Take `ab` and `a*a*`. Skip the first star and take the `a` with the second. Or take it with the first star, then skip that star. Both now ask whether `b` matches `a*`, and each works it out alone.

One call can make two more, and each call moves on in the text or the pattern. For `m` letters and `n` pattern characters, that is O(2^(m + n)) time in the worst case. The space is O(m + n), for the calls still open.

## Fill a table from the end

What is left of the text and the pattern decides the answer, not the choices that led there. So there are only `(m + 1) × (n + 1)` different questions. Answer each one once and keep it in a table.

The cell `ok[i][j]` says whether the text from `i` on matches the pattern from `j` on. It needs only cells further down or to the right:

- At a star, look two cells right to skip, or one cell down to take a letter that fits. One true is enough.
- At a plain letter or a dot, look one down and one right, if the letter fits.

So fill it from the bottom right corner, where both have run out. An empty text matches an empty pattern, so that corner is true. The answer is the top left cell.

The picture below fills the table for `aaa` and `a*a`. Watch the first column: each true passes up to the cell above it, one more letter taken each time.

<figure data-figure="table"></figure>

This is dynamic programming.

### The traps

- **The last row needs filling too.** The text is used up there, but a pattern such as `a*` still matches nothing. So the loop over `i` starts at `m`, and the code checks `i < m` before it reads a letter.
- **Filling from the top left** reads cells that aren't worked out yet.

### The cost

There are `(m + 1) × (n + 1)` cells, and each reads at most two others. That is O(m · n) time and O(m · n) space. At the limits it is 441 cells.
