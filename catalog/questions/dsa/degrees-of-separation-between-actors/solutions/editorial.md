## Expand outward from a

Two actors can be linked through people neither of them ever met. There may be many routes between them, some short and some long. We need to know whether the shortest one has at most 6 steps.

### The slow way

The simplest idea is to follow every chain of movies up to six steps long. That gets out of hand fast. If each actor has 100 co-stars, there are 100 choices at every step, so six steps make a trillion chains. Most of them visit the same people again and again.

Each actor only matters once: at the fewest steps it takes to reach them. So work in rounds. Round 1 finds everyone one step from `a`, round 2 everyone two steps away, and so on. This is breadth-first search, or BFS.

### Open each movie once

How do we find the next round? We could first write down every pair of actors who share a movie. But a movie with 100 actors holds 4,950 pairs, and a thousand such movies make about 5 million.

We don't need the pairs. When we open a movie, we reach everyone in it. Nobody new can come from opening it again. So build a hash map from each actor to their movies, and open each movie only the first time we meet it.

The picture below runs this on the second example. Watch the row of people reached, and how often a movie is skipped.

<figure data-figure="open-once"></figure>

### Stop after six rounds

Each round is one more step, so the limit is a loop that runs six times. If `b` turns up in an opened movie, return `true`. If all six rounds pass without `b`, return `false`.

The picture below runs the first example, a chain where the two actors are seven steps apart.

<figure data-figure="six-rounds"></figure>

"At most 6" includes 6. A loop of five rounds returns `false` on the test `exactly-six`, where the answer is `true`. A loop with no limit returns `true` on `reversed-chain`, where the actors are nine steps apart.

### Why rounds, and not one route at a time

Take everyone at `k` steps. Each of them shares a movie with someone at `k - 1` steps, so round `k` finds them. No earlier round could. So the first time we reach an actor is by a shortest route, and it is safe to never visit them again.

That stops being true if we follow one route to its end before trying the next. This is depth-first search. The picture below shows it on the test `long-way-first`, where the answer is `true`.

<figure data-figure="long-way"></figure>

### Cost

Let T be the number of names listed across all the movies. Building the map reads each name once. After that, each movie is opened at most once, which reads each name once more. Each actor's list of movies is also walked at most once, and those lists hold T entries together. So the time is O(T).

The map, the opened marks and the people reached take O(T) space.
