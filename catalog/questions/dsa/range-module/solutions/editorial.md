## Keep a sorted list of pieces and rebuild it on every call

One range can be a billion wide, so we can't mark its numbers one by one. A range also holds fractions, which can't be listed at all.

But the calls are few. The tracked numbers form unbroken stretches, and we only need the two ends of each one. Call each stretch a piece, and keep the pieces in a list, sorted by start.

To add a range, walk every piece. A piece clear of the range is copied to a new list. A piece that overlaps or touches it joins it, and the range grows to cover both.

To remove a range, walk every piece again. Copy only what lies outside the removed range. A piece can lose its front, its back, its middle or all of it.

The picture below runs the fourth example, one piece per step. Watch the green range grow as pieces join it, and watch what the red one cuts off.

<figure data-figure="look-at-every-piece"></figure>

A query is true when one piece covers all of its range. It must be a single piece, because two pieces always have a gap between them.

This is correct, but every call looks at every piece. With `k` pieces, a query costs O(k). An add also sorts the list again, so it costs O(k log k). Separate adds can leave thousands of pieces, and then each call walks thousands. The space is O(k).

## Keep sorted, separate pieces and binary-search them

Look at the picture again. Many steps only copied a piece that the call never touched. The pieces a call changes are always next to each other, because the list is in order.

So find the first and the last of them, and leave the rest alone. The pieces are sorted and never overlap, so their starts go up, and so do their ends. We keep the two in separate lists, `starts` and `ends`, and can run a binary search on either one.

- **Add:** `i` is the first piece that ends at `left` or later. `j` is the first piece that starts after `right`. Every piece from `i` up to `j`, not counting `j`, overlaps or touches the range. One piece replaces them all.
- **Remove:** `i` is the first piece that ends after `left`. `j` is the first piece that starts at `right` or later. Those from `i` up to `j` go, and the parts that stick out on each side are put back.
- **Query:** `k` is the last piece that starts at or before `left`. No other piece can cover `left`, so check whether `k` ends at `right` or later.

The picture below runs the same example, one call per step. The orange pieces are the ones a call picks. The rest are never looked at one by one.

<figure data-figure="touch-only-these"></figure>

### Why it's correct

Pieces before `i` end too early to meet the range, and pieces from `j` on start too late. So nothing outside the two searches can change. After each call, the pieces are still sorted, with a gap between any two. That is what the next search relies on.

An add must join pieces that only touch. Add 10 to 14, then 14 to 20: no number is missing, so a query for 10 to 20 is true. Two separate pieces would answer false. The test `touching-adds` catches this.

A remove is the other way round. A piece that ends exactly where the removed range starts loses nothing. So the two searches treat equal ends differently from an add.

### Cost

Say there are `n` pieces. Each call adds at most one, so `n` is never more than the number of calls. A binary search takes O(log n), and that is all a query needs.

In Python and JavaScript, putting a piece into a list shifts everything after it. So an add or a remove is O(n) in the worst case, though a shift is very fast.

C++ and Java have a sorted map, a structure that keeps its keys in order. There, `pieces` maps each start to its end, and nothing shifts. One call may delete many pieces, but each piece is deleted only once. So an add or a remove takes O(log n) on average over all the calls. The space is O(n) in every language.
