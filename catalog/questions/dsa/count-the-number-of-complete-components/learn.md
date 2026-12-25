## Pattern

Find the groups with union-find, then test each group with two numbers: its size and its link count.

## Key insight

A group of `k` vertices has `k × (k - 1) / 2` pairs. No link repeats, so each link fills a different pair. A group with as many links as pairs has every pair linked. With fewer, some pair has no link.

## Questions that lead there

1. Show `question`. Which groups do you see, and is each one complete?
2. How could you check a group with no cleverness at all? How many pairs would you look for among 50 vertices?
3. Each link joins one pair, and no link repeats. Can two links fill the same pair?
4. So if a group has as many links as pairs, can a pair be left without a link?
5. How do you find the groups? If every vertex starts alone, what should one link do? Show `merge`, then step through it.
6. On the third step of `merge`, nothing is merged. Does that link still matter?
7. Which group does a link belong to? Does it matter which end you look from? Show `count-links`, then step through it.
8. How many pairs does a group of three have? Show `check-groups`, then step through it.
9. Why does `check-groups` stop only at roots?
10. How many pairs does a lone vertex have, and how many links?
11. Is it enough to check one vertex of each group? Show `one-vertex`, then step through it.

## Traps

- **Counting every group.** Ask whether a path of three vertices is complete. Let them run `path-trap`.
- **Checking one vertex only.** Ask whether one vertex linked to all the others means the others are linked to each other. Let them run `star-trap`.
- **Forgetting the lone vertex.** Ask what a single vertex needs to be complete. Let them run `lone-vertex`.
- **Counting only the links that merge.** Ask what the third link of a triangle does. Let them run `example-1`.

## Prerequisites

- Graphs as links between vertices, and what a group of linked vertices is.
- Following a chain of parents until it stops.
