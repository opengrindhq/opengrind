You have a row of children and a pile of cookies. Child `i` has greed factor `g[i]`, and cookie `j` has size `s[j]`.

A child can take a cookie only when both of these hold:

- The cookie's size is at least the child's greed factor.
- The two numbers have the same parity: both are even, or both are odd.

Each child takes at most one cookie, and each cookie goes to at most one child. Some cookies may be left over.

<figure data-figure="question"></figure>

Return the largest number of children who can get a cookie. If nobody can, return `0`.

## Constraints

- `1 <= g.length <= 10^5`
- `1 <= s.length <= 10^5`
- `0 <= g[i] <= 10^9`
- `0 <= s[j] <= 10^9`
