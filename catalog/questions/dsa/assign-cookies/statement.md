A parent is giving cookies to their children. Child `i` is satisfied by a cookie of size `g[i]` or bigger. Cookie `j` has size `s[j]`.

Each child gets at most one cookie, and each cookie goes to at most one child. Cookies can't be split, and some may be left over.

<figure data-figure="question"></figure>

Return the largest number of children who can be satisfied. If there are no cookies, return `0`.

## Constraints

- `1 <= g.length <= 3 * 10^4`
- `0 <= s.length <= 3 * 10^4`
- `1 <= g[i], s[j] <= 2^31 - 1`
