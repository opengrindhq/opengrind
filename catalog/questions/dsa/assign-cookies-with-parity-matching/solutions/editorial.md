## Each child takes the smallest cookie allowed

A big cookie can feed almost any child with the same parity. A small one can feed only a child who needs little. So the hard part is choosing which cookie to spend on whom.

Spend as little as possible. Take the children from least need to most. Give each one the **smallest** unused cookie that is big enough and has the right parity.

The picture below runs this on example 4. Each step is one child, and fills one row of the grid.

<figure data-figure="smallest-fit"></figure>

It is correct. Suppose a best plan gives this child a bigger cookie. Swap it for the smallest allowed one. If another child had that smaller cookie, they take the bigger one, which has the same parity. Nobody loses a cookie. If the plan gives this child nothing, hand them the smallest allowed cookie. At most one other child loses theirs, so the count is no lower.

But every child looks at every cookie. That is O(n·m) for `n` children and `m` cookies, on top of O(n log n) for sorting the children. With 100,000 of each, it is 10 billion looks. The space is O(n + m), for the sorted needs and a used mark on each cookie.

## Match each parity group greedily

Without parity, we could sort both lists and walk them together, offering each cookie to the first child waiting. The tempting fix is to keep that one line, and skip a cookie when its parity is wrong. The picture below tries it. Watch the child who needs 5.

<figure data-figure="stuck-line"></figure>

That child needs an odd cookie, and only even ones are left. They hold up the line, and the child behind them, who needs 6, never gets a turn.

An even child and an odd child never want the same cookie. So they shouldn't share a line. Split the children and the cookies into an even group and an odd group, sort each, and solve them one at a time. Within a group, parity no longer matters:

- **The cookie is too small** for the waiting child who needs least. Every other waiting child in the group needs at least as much, so it fits none of them. Skip it, and the same child keeps waiting.
- **It is big enough.** Give it to that child. Every later cookie in the group is at least as big, so it suits the others at least as well.

The picture below walks both groups. The first approach looked at all 20 pairs. This one compares only 4, and the two groups together feed 3 children.

<figure data-figure="two-walks"></figure>

Always taking the choice that looks best now, and never undoing it, is called a **greedy** algorithm.

### Why nobody is missed

No cookie can cross from one group to the other. So the best total is the best for the even group plus the best for the odd group. Inside a group, a skipped cookie is too small for everyone still waiting, and every other cookie feeds one child until all are fed.

### The traps

- **Ignoring parity.** With `g = [1]` and `s = [2]`, the cookie is big enough, but the answer is 0.
- **Asking for a strictly bigger cookie.** With `g = [7]` and `s = [7]`, the answer is 1. The comparison is `>=`.

### Cost

Sorting takes O(n log n + m log m) time. Splitting the lists and walking the groups look at each child and each cookie a fixed number of times, so they add only O(n + m). The sorted groups take O(n + m) space.
