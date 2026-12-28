## Alternate groups by depth parity

Every bracket can go to group A or group B, so a string of `n` brackets has 2ⁿ splits. Trying them all works for ten brackets and is hopeless for ten thousand. We need a rule that places each bracket the moment we read it.

Start with what makes a string deep. Two pairs side by side add no depth. Only a pair inside another pair does. So for each bracket, count the pairs open around it. Call that count its level.

The picture below finds every level in the first example. Watch where the two brackets of a pair land.

<figure data-figure="levels"></figure>

Both land on the same row. An opening bracket reads the depth before its own pair opens. A closing bracket reads it after its own pair closes. Either way, that is the number of pairs around the whole pair.

The tallest column also tells us the best we can hope for. Three pairs are open there, and only two groups can hold them. One group must hold at least two. In general, a string of depth `d` can't get below half of `d`, rounded up.

### A first try

We could peel off the outer layer: level 0 goes to A, and everything inside goes to B. The picture below tries it on `(((())))`.

<figure data-figure="outer-only"></figure>

Group B is 3 deep, but 2 was possible. A took one level and left B the other three.

### Let the levels take turns

Two pairs on the same level never sit inside each other. So a group is only as deep as the number of levels it holds. Share the levels evenly, and the depth is shared evenly too.

The simplest way is to take turns: even levels to A, odd levels to B. That is the level's remainder when divided by 2, also called its parity. The picture below runs it on the first example. Watch the colours in the tallest column.

<figure data-figure="alternate"></figure>

### Why it's correct

**Both groups are valid.** The two brackets of a pair share a level, so they share a group. Taking out whole pairs never breaks the ones left behind.

**No split is shallower.** A string of depth `d` has levels 0 to `d - 1`. Taking turns gives each group at most half of them, rounded up. That is exactly the limit we found above.

The easy slip is to read the depth at the same moment for both kinds of bracket. On `()`, reading it before each change gives 0 for `(` and 1 for `)`. The pair is torn apart, and neither group is valid.

### Cost

Each bracket takes one step of constant work, so the time is O(n). The list we return has one value per bracket, which is O(n) space. Beyond that list we keep only the current depth, its level and its group.
