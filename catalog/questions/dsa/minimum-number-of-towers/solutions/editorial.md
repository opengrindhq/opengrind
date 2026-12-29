## Tightest tower that fits

A cube often fits on several towers, and it never moves again. Pick the wrong one, and a later cube has nowhere to go.

Trying every choice is correct, but far too slow. If each cube could go on two towers, the number of ways would double with every cube. We need a rule that picks one tower and is never wrong.

A tower's top is all that matters to later cubes. Say a cube of size 2 fits on tops 3 and 8. Either way, one of those tops becomes 2. Cover the 3, and the 8 stays open. Cover the 8, and only the 3 is left, which holds less.

So put each cube on the **smallest top that is still larger** than it. If two such tops tie, take the left one. If no top is larger, the cube must start a new tower, at the right end. Taking the best-looking choice now and never undoing it is called a greedy rule.

The picture below runs the rule on the fourth example. Watch the step where cube 2 has two green tops.

<figure data-figure="tightest"></figure>

The next picture breaks the rule on the same cubes. It uses the largest top that fits. Cube 2 covers the 8, so cube 5 has to start a tower.

<figure data-figure="roomiest"></figure>

### Why no other way uses fewer

First, look at the tops from left to right in the first picture. They never go down, and each cube keeps it that way:

- **It lands on a tower.** While the tops are in order, the smallest top that fits is the first one larger than the cube. The tops to its left are not larger than the cube. The tops to its right are at least as large as the one it covers.
- **It starts a tower.** No top is larger than the cube, and it goes at the right end.

So whenever a cube is placed, the top just to its left is an earlier cube that is no larger.

Now start from the cube that opened the last tower, and step left like this, tower by tower. That gives one cube from each tower. In the order they arrive, they never get smaller. No two of them can share a tower, because a later cube only goes on a strictly larger one. So every method needs at least this many towers.

In the first picture those cubes turn blue at the last step: 2, 4 and 4.

### Cost

Each cube looks at every top, and there can be as many towers as cubes. That is O(n²) time. Every cube is stored once, so the space is O(n).

## Patience sorting

The tops never go down from left to right, and each cube lands on the first top larger than it. A list in order can be searched by halves. That is binary search: compare the cube with the middle top, and drop the half that can't hold the answer. If the middle top is not larger, drop it and everything to its left. If it is larger, drop everything to its right.

The cubes under a top never matter again, so keep only `tops`. The new cube replaces the top it lands on, or joins the end as a new tower. The answer is the length of `tops`.

The picture below places the same cubes. Blue marks the only tops the search compared. In the last two steps, it skips one.

<figure data-figure="tops-only"></figure>

This method is known as patience sorting, after a card game that deals cards onto piles in the same way. The number of towers equals the length of the longest non-decreasing subsequence. That is the longest group of cubes, in arrival order, that never gets smaller.

### The trap

An equal top can't hold a cube. So the search must find the first top *larger* than the cube, not the first that is at least as large. On `[2, 2, 1, 3]`, the second version puts one 2 on the other. It returns 2, but the answer is 3.

### Cost

Each cube does one binary search over at most `n` tops, so the time is O(n log n). With 2,000 tops, a search compares at most 11 of them. The space is O(n), for `tops`.
