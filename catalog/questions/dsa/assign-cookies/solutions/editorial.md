## Each child takes the smallest cookie that fits

A big cookie can feed almost anyone. A small one can feed only a child who needs little. So the hard part is not finding a cookie that fits, but choosing which one to spend.

The first idea is to let each child take the first cookie that fits. The picture below runs it on example 4. Watch where the cookie of size 8 goes.

<figure data-figure="first-fit"></figure>

The child who needs 2 takes the 8. The child who needs 7 then has nothing, and only 2 children are fed. The answer is 3.

So spend as little as possible. Take the children from least need to most, and give each one the **smallest** unused cookie that is big enough. In the picture below, each step is one child, and fills one row of the grid.

<figure data-figure="smallest-fit"></figure>

It is correct. Suppose a best plan gives this child a bigger cookie. Swap it for the smallest one that fits. If another child had the smaller cookie, that child takes the bigger one instead. Nobody loses a cookie. If the plan gives this child none, hand them this one, and at most one other child goes without. The count is no lower.

But every child looks at every cookie. That is O(n·m) for `n` children and `m` cookies, on top of O(n log n) for sorting the children. With 30,000 of each, it is 900 million looks. The space is O(n + m), for the sorted needs and a used mark on each cookie.

## Sort both lists and walk the cookies once

Most of those looks are wasted. Sort the cookies as well, and take them from smallest to largest. Now each cookie needs only one question: does it fit the waiting child with the least need?

- **It doesn't fit.** Every other waiting child needs at least as much, so it fits none of them. Skip the cookie, and the same child keeps waiting.
- **It fits.** Give it to that child. It is the smallest cookie left, so nothing smaller is being missed. Every later cookie is at least as big, so it suits the other children at least as well.

The picture below runs this on the same example. Watch the grid: each step looks at one pair, and crosses out the pairs that no longer matter. The first approach looked at all 20 pairs. This one looks at 5.

<figure data-figure="walk"></figure>

Always taking the choice that looks best now, and never undoing it, is called a **greedy** algorithm. Moving one position along each list as you go is called **two pointers**.

### Why nobody is missed

A cookie is skipped only when it is too small for everyone still waiting. It might fit a child already fed, but that child has a cookie, so moving it there would not feed anyone new. Every other cookie feeds one child, so no cookie that could help is wasted.

If the children run out first, the loop has nobody left to compare with. That is why the code checks `child < len(needs)` before it reads `needs[child]`.

### The traps

- **Asking for a strictly bigger cookie.** With `g = [7]` and `s = [7]`, the child is satisfied and the answer is 1. The comparison is `>=`.
- **Moving to the next child when a cookie is too small.** The child stays and only the cookie changes. In example 4, the size 1 is too small, but the next cookie, 3, feeds that same child.

### Cost

Sorting takes O(n log n + m log m) time. The walk after it looks at each cookie once, so it adds only O(m). The sorted copies take O(n + m) space.
