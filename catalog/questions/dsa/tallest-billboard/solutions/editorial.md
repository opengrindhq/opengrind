## Try every split

The two posts must match exactly, and some rods may have to stay on the ground. Nothing says which ones.

The simplest way is to try everything. Each rod has three choices: the first post, the second post, or left out. For each way, add up both posts. If they are equal, keep the height when it is the best so far.

The picture below does this for two rods of 5. Each step is one way to place them. Watch for the rows where the two heights are the same.

<figure data-figure="every-way"></figure>

It is correct, because no way is skipped. But each extra rod triples the ways. For `n` rods there are 3^n, and 20 rods make about 3.5 billion. Adding up the posts takes one pass over the rods each time. That is O(3^n × n) time and O(n) space, which is far too slow.

## Track the gap between the posts

Place the rods one at a time. Partway through, many different choices have been made. How much of that do we need to remember?

The picture below takes the rods 1, 2 and 1 and places the first two in two ways. Both leave the posts 1 apart. Then the last rod comes.

<figure data-figure="same-gap"></figure>

What later rods do depends only on the gap, the distance between the two heights. The same rods that level one pair level the other. So the pair with the taller shorter post always finishes at least as high.

That is the insight: **for each gap, keep only the tallest shorter post.** Every other way to reach that gap can be forgotten.

So keep a table with one entry per gap. For each rod, copy the table, because the rod may be left out. Then take every gap in the old table and try the rod on both posts:

- **On the taller post.** The gap grows by the rod. The shorter post stays the same.
- **On the shorter post, when the rod is no longer than the gap.** The gap shrinks by the rod. The shorter post grows by the rod.
- **On the shorter post, when the rod is longer than the gap.** It passes the other post, so the two swap roles. The new gap is `rod - gap`. The old taller post is now the shorter one, at `shorter + gap`.

A box in the new table changes only when the new height beats the one there. The picture below runs this on the same three rods. The old boxes hold the table before the current rod, and the new boxes the table with it. A blue arrow puts the rod on the shorter post, an orange one on the taller post.

<figure data-figure="moves"></figure>

Gap 0 means the posts are level, so its entry is the answer. Building a table from smaller answers like this is called dynamic programming.

### Why nothing is missed

Every rod is tried on both posts and left out, from every gap reached so far. The only ways we drop are ones that share a gap with a pair at least as good.

Three near-misses fail here:

- **Using every rod.** On `[3, 3, 5]` the 5 has to stay out. Without the copy, the code returns 0 instead of 3.
- **Placing the biggest rods first.** On `[1, 4, 6, 9, 2]`, always filling the shorter post when the rod fits ends at 13 against 9. The answer is 11.
- **Updating one table in place.** A rod can then be read back and used again. On `[7]` that returns 7, though one rod can't make two posts.

### Cost

Call the sum of all rods S. The gap is never more than S, so the table has at most S + 1 entries. Each rod visits each entry once, with constant work. That is O(n × S) time. With 20 rods and a sum of 5000, it is about a hundred thousand visits. Only two tables are kept, the old and the new, so the space is O(S).
