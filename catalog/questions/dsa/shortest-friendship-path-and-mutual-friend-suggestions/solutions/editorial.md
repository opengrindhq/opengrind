## Breadth-first search from the target, then walk forward

Finding a short chain is not the hard part. Many chains can be equally short, and we must return the smallest one.

The direct way is to grow every chain from the source, one friendship at a time, until some reach the target. Then compare them. But each user on the way may have two good friends to go on to. Twenty such choices in a row make about a million chains, all equally short.

We don't need the chains. We need to know, at each user, which friends still lead to the target in time.

### Count hops from the target

A hop is one friendship crossed. Suppose we know how many hops every user is from the target. Then a good friend to go to is easy to spot: it is one hop closer.

So start at the target and spread outward. Its friends are 1 hop away, their new friends are 2, and so on. A queue, a line where the first in is the first out, keeps the near users ahead of the far ones. This search is called breadth-first search, or BFS.

The picture below runs it on the fourth example. Each colour is one hop count. Watch the colours spread out from user 6.

<figure data-figure="hops"></figure>

A user the search never reaches keeps -1. If the source is one of them, there is no chain. The first two lists are then `[]` and `[-1]`.

### Walk from the source

Now stand on the source and walk forward. Each step goes to a friend with a count exactly 1 lower. If several qualify, take the smallest.

<figure data-figure="walk"></figure>

Every friend with that count can still finish in time, so no choice makes the chain longer. That is why taking the smallest is safe. Chains are compared user by user from the front, and an earlier smaller user beats anything that comes later.

### Why not search from the source?

The usual search starts at the source and remembers each user's parent, the user that reached it first. Following the parents back gives a shortest chain. Which one it gives depends on the order of the friend lists.

The picture below runs that on the test `parent-path-trap`, where user 0's list is `[2, 1]`.

<figure data-figure="first-parent"></figure>

Counting hops from the source and then walking forward fails too. A friend one hop farther from the source may lead nowhere. On `hub-suggestions`, that walk goes from 0 to 1 to 5 and gets stuck. The counts must say how far is left, not how far we have come.

### Count shared friends

A shared friend sits between two people. So we read the list of each friend of the source, and add 1 for every name we meet. A name that comes up twice has two shared friends. We skip the source and the friends it already has.

<figure data-figure="suggestions"></figure>

At the end, sort by count, largest first, and by the smaller number on a tie. This part needs no search, and works even when there is no chain.

### Cost

Let `n` be the number of users and `m` the number of friendships. The search takes each user once and looks at each friendship at most twice, once from each side. The walk and the tally also read each list at most once. Sorting `k` suggestions adds O(k log k). The time is O(n + m + k log k).

The hop counts, the queue and the tally each hold at most one entry for each user. That is O(n) space on top of the graph, which itself takes O(n + m).
