## Recount every substring

One beauty is easy: count the letters, then take the largest count minus the smallest. The hard part is that a string has many substrings, and they overlap.

The direct way takes each substring on its own. Pick a start and an end, count the letters between them from scratch, and add the beauty to a total. Only letters that appear get a count, so an absent letter never becomes the smallest.

The picture below runs this on `aaba`. The grid has a cell for every substring: its row is the start, its column the end. Watch the orange letters.

<figure data-figure="recount"></figure>

It is correct, because every cell gets filled. But the orange letters were all counted one step earlier. We throw those counts away and read the same letters again.

There are about n²/2 substrings, and each one can be up to n letters long. That is O(n³) time. For 500 letters it comes to about 21 million letter reads. The counts hold at most 26 letters, so the space is O(1).

## Grow each substring one letter at a time

Move one cell to the right in the grid, and the substring gains one letter at its end. All its other letters are the same. So the old counts are still right, apart from one, which goes up by 1.

So fix a start and empty the counts once. Then move the end right, one letter at a time. At each stop, add the new letter, read the largest and smallest count, and add their difference to the total. When the end reaches the last letter, go to the next start.

The picture below fills the same grid this way. Each step adds one box to one row of the counts. The green boxes are what the longer row has beyond the shorter one, which is the beauty.

<figure data-figure="grow"></figure>

The green cells add 1, 2 and 1, so the total is 4. This way reads 10 letters, one for each cell. Recounting read 20.

### Why it's correct

Every substring has one start and one end, so it is one cell of the grid. The loops visit each cell once, so nothing is missed or added twice. When we reach a cell, the counts hold the letters from its start to its end, and nothing else.

Two slips break this:

- **Counting absent letters.** With 26 counts in an array, most of them are zero. If the smallest count is taken over all 26, it is 0 for almost every substring. On `s = "ab"` that returns 3, but the answer is 0. Skip the zeros.
- **Not emptying the counts at a new start.** Letters from before the start stay in the counts. On `s = "ab"` that returns 1 instead of 0.

### Cost

There are about n²/2 substrings, and each step reads 26 counts to find the largest and smallest. That is O(26 · n²) time. For 500 letters it is 125,250 substrings and about 3.3 million count reads. The 26 counts are the only storage, so the space is O(26), which is constant.
