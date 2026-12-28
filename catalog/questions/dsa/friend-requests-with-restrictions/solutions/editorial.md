## Track groups and check restrictions on each join

Friendships chain. Two people may be allowed to meet, yet their friends may not. So looking only at the two people in a request isn't enough.

The picture below makes that mistake on a new example. Watch the last request: persons 3 and 1 are not a forbidden pair, but accepting them links 0 with 1.

<figure data-figure="chain"></figure>

The direct fix is to search. For each request, start at `u` and follow every friendship to find everyone linked to `u`. Do the same from `v`. Then check whether any forbidden pair has one person in each set. This is correct, but it walks the same friendships again for every request.

We don't need the friendships, only who is linked to whom. **Give everyone a group label, and two people are linked exactly when their labels match.** Everyone starts with their own number, alone in a group.

For a request between `u` and `v`, read their two labels:

- If the labels match, the two are already linked. Nothing new is linked, so accept.
- If they differ, look at every forbidden pair. If one has a person in each of the two groups, refuse.
- If no pair does, accept. Everyone with the label of `v` takes the label of `u`.

The picture below runs this on the fourth example. The group of the first person is blue, and the group of the second is orange. Watch the forbidden pairs: a request is refused when one pair has both colours.

<figure data-figure="groups"></figure>

### Why it is right

Before each request, no forbidden pair shares a group. That holds at the start, when everyone is alone.

Joining two groups links each person in one with each person in the other, and changes nothing for anyone else. So a forbidden pair becomes linked only if it has one person in each group. That is exactly what we check. A refused request changes no label, so the rule still holds for the next one.

### Where it goes wrong

A pair `[x, y]` can meet the two groups in either order. The blue person may be `x` or `y`, so test both ways. On `restrictions = [[2, 1]]` and the request `[1, 2]`, testing one way accepts a request that must be refused.

Save the two labels before you change any. If the loop compares with `group[v]` as it goes, that value changes when the loop reaches `v`. The people after `v` then keep the old label. In the first example, person 2 is left behind when 0 joins 1. The last request is then accepted by mistake.

### Cost

Each request reads every forbidden pair once, and may relabel all `n` people. With `R` requests and `K` forbidden pairs, that is O(R × (K + n)) time. At the limits it is about 2 million steps. The labels take O(n) space.

Tracking groups that only ever join is the job of union-find. Labels are its simplest form. The usual version gives each person a parent and joins two groups by changing one parent. It finds a person's group by following parents up. Here the check of every forbidden pair stays, so the gain is small.
