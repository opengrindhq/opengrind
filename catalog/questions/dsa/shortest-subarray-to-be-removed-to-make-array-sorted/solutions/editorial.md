## Try every block to remove

Removing a block leaves two pieces: a left part and a right part. Each must be in order, and they must also fit where they meet. We don't know where either part should stop.

The simplest way is to try every block. Cut it out, check that what is left never goes down, and keep the shortest block that passes.

The picture below runs this on the fourth example, `[2, 4, 8, 1, 5, 6]`. The grid has a cell for every cut. Its row is the last value kept on the left, and its column is the first value kept on the right. Each step fills one row.

<figure data-figure="every-block"></figure>

It is correct, because no block is skipped. But there are about n²/2 blocks, and checking one reads up to n values. That is O(n³) time, far too slow for 100,000 values. Each check also builds what is left, so it takes O(n) space.

Look at the finished grid. In each row with a cut that works, the cuts fail up to some column and work from there on. That column never moves left as we go down. We only need to follow this edge.

## Join two runs

Start with the longest stretch at the right end that is in order. In the example it is `1, 5, 6`. A right part that starts any earlier goes down inside, so it can never work. Let `r` be where this stretch starts. Cutting everything before `r` works, so that is the first best length.

Now let the left part grow, one value at a time, for as long as it stays in order. Call its last value `last`. The right part can follow it only from the first value that is at least `last`.

**The next left value is never smaller, so a right value that is too small now stays too small.** So `r` only moves forward. Each time it stops, the block to cut is what lies between the two pointers: `r - left - 1` values.

The picture below runs this on the same example. Watch `r`: it moves only when its value is too small. In the grid, one cut is measured in each row it reaches, and the other cells are ruled out without a check.

<figure data-figure="join"></figure>

Two positions that both move forward like this are called two pointers. Brute force checked all 28 cuts. Here four are measured, and the shortest removes the 8 and the 1.

### Why nothing is missed

Every cut that works keeps a left part that is in order, possibly empty. For each of those left parts, we stop at the earliest right start that works. A later start only removes more. So the shortest cut is always among those measured.

Two mistakes come close:

- **Not checking where the parts meet.** On `fit-trap`, `[2, 3, 9, 1, 4]`, both `2, 3, 9` and `1, 4` are in order, so it looks as if nothing must go. But 1 can't follow 9. The answer is 2.
- **Treating equal values as out of order.** On `all-equal-row`, six 4s, the answer is 0. `r` moves only while its value is strictly smaller than `last`.

If the whole list is in order, `r` reaches position 0. Then the best is 0 and the second loop never runs.

### Cost

Finding the right stretch reads each value at most once. After that, `left` and `r` only move forward, so each takes at most n steps. That is O(n) time. Only a few numbers are stored, so it is O(1) space.
