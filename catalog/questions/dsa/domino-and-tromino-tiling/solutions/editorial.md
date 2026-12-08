## Count the covers one column at a time

Let `f(k)` be the number of covers of a board `k` columns wide, with `f(0) = 1`, `f(1) = 1` and `f(2) = 2`.

A cover of width `n` either ends on a flat edge, or it leaves a stepped edge that one more L-tromino must close. Two flat endings come from a vertical domino, or from two horizontal dominoes. The stepped endings are counted by a second quantity, `g(k)`: the number of covers of a shape where one row is one square longer than the other, and the longer row ends at column `k`. The two quantities satisfy:

- `f(n) = f(n-1) + f(n-2) + 2 * g(n-1)`
- `g(n) = f(n-2) + g(n-1)`

The factor 2 is for the two mirror-image ways a stepped edge can be made. Substituting the second equation into the first gives the single relation `f(n) = 2 * f(n-1) + f(n-3)`, which only needs the last three counts.

Take a board 6 columns wide. The values of `f` are 1, 1, 2, 5, 11, 24, 53 for widths 0 to 6. The values of `g` for widths 0 to 5 are 0, 0, 1, 2, 4, 9. Check width 6: `f(6) = f(5) + f(4) + 2 * g(5) = 24 + 11 + 18 = 53`.

The loop does constant work per column, so the time is O(n) and the space is O(1). Take the remainder after every step, so the numbers stay small.
