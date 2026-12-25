## Check every piece

What's hard here: only the largest value of a piece must be in range. Smaller values may sit beside it, but one value that is too big spoils the piece. And a long list has billions of pieces, so we can't look at each one. Looking at each one is still the place to start.

Fix a start. Move the end one entry at a time, and keep the largest value so far. Each time it lies from `left` to `right`, count one piece. Then do the same from the next start.

The picture below runs this on the first example. The grid has a cell for every piece: its row is the start, its column the end.

<figure data-figure="every-piece"></figure>

No piece is skipped, so the count is right. But a list of `n` entries has about n²/2 pieces. That is O(n²) time. For 100,000 entries it is about 5 billion checks, which is too slow. We store a few numbers, so it is O(1) space.

Now look down a column of the grid instead of along a row. Every piece in it has the same end.

## Remember the last blocker and the last in-range entry

Call an entry above `right` a blocker. For one end, `i`, how many starts work? Two rules decide it:

- **The piece holds no blocker.** So it starts after the last blocker.
- **The piece holds an entry in range.** So it starts at the last in-range entry, or before it.

The insight: the starts that work are one unbroken stretch, and two positions give both its ends. So we scan once and keep `last_blocker` and `last_inside`, each -1 until we see such an entry. At each end:

1. If the new entry is a blocker, move `last_blocker` here. If it is in range, move `last_inside` here. An entry below `left` moves neither.
2. The starts from `last_blocker + 1` to `last_inside` work. That is `last_inside - last_blocker` of them, or none when this is negative. Add them.

In the picture below, each step settles a whole column. Watch the green cells: they start below the red ones, or at the top if there are none, and stop at the row of the purple entry. When a small entry joins, the green stretch keeps its rows and moves one column on.

<figure data-figure="one-column"></figure>

The columns add 0, 2, 2, 0, 0, 2 and 2, which makes 8.

### Why nothing is missed

Every piece has one end, so it sits in exactly one column. If it starts after the last blocker, no value is above `right`. If it also starts no later than the last in-range entry, it holds that entry, so its largest value is at least `left`. Break the first rule and the piece is too big. Break only the second and every value is below `left`.

### Three traps

- **Forgetting the lower bound.** On `[1, 3]` with bounds 2 and 3, counting every piece without a blocker gives 3. The lone 1 is too small, so the answer is 2.
- **Cutting the list at small entries.** On `[1, 3, 1]` with bounds 2 and 3, counting only inside runs of in-range entries gives 1. The 3 can take a 1 on either side, so the answer is 4.
- **Letting the count go negative.** On `[2, 2, 6, 2, 2]` with both bounds 2, the 6 comes after the last in-range entry. There `last_inside - last_blocker` is -1. Adding it gives 5, but the answer is 6.

### Cost

Each entry costs a few comparisons and one subtraction. That is constant work, so the scan is O(n) time. We store two positions and a few numbers, so it is O(1) space.
