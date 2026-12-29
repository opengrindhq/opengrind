## Read the whole row once for each type

Counting the dishes of a type is easy. But two dishes of the same type that touch can't both be picked, so a type may get fewer picks than it has dishes.

Start with one type and forget the others. Walk the row from the left. Pick a dish of that type unless its left neighbour was picked. Picking the first dish you can is safe: it blocks only the one dish after it, and waiting never leaves more room.

Now do that for every type, from small to large. Move to a later type only when it has strictly more picks. A tie then stays with the smaller type.

The picture below runs this on the fourth example. Each step fills one line, and a green cell is a pick. In the last line, type `7` has three dishes together, and the middle one is left out.

<figure data-figure="per-type"></figure>

This is correct, but look at how little each walk uses. Every dish belongs to one type, yet every walk reads all of them. With `k` types that is O(n × k) time. A row of 100,000 dishes, all of different types, needs 10 billion reads. The marks for one walk take O(n) space.

## Count every other dish in each run

A dish can only clash with its neighbours. A neighbour of another type doesn't matter, because each type is counted on its own. So the only clashes are inside a run, a block of equal dishes side by side.

That means one read of the row is enough for all the types. Number the dishes inside each run: 1, 2, 3 and so on, starting again at 1 when the type changes. Pick the dishes at odd places, and add each pick to its type's count.

The counts live in a hash map, which finds a type's count in one step on average. The picture below runs this on the same row. Watch the place go back to 1 at each new block.

<figure data-figure="one-pass"></figure>

One question is left: which type wins? Go through the counts and keep the best. The map doesn't hold the types from small to large, so check a tie directly. On equal counts, the smaller type wins.

<figure data-figure="choosing"></figure>

### Why the count is right

Take a run of 5 dishes. Split it into neighbouring pairs, with one dish left over: 2 + 2 + 1. Each pair gives at most one pick, and so does the last dish, so 3 is the most possible. Places 1, 3 and 5 reach it. The same split works for any length, so a run gives half its length, rounded up.

Runs of the same type never touch each other, or they would be one run. So their picks simply add up.

Counting all the dishes goes wrong on `[5, 5, 8, 5, 5, 8, 8, 8]`. Both types have four dishes, so that count ties and returns 5. But the 5s give 1 + 1 = 2 picks, and the 8s give 1 + 2 = 3. The answer is 8.

### Cost

Each dish is read once, with constant work on average for its count. The loop over the counts sees each type once. That is O(n) time. The map holds one entry for each type, so the space is O(k) for `k` distinct types.
