## Compare the parts of every cut

Two lengths decide a cut: how long `nums1` is and how long `nums2` is. `nums3` gets what is left. Checking one cut is easy. The hard part is that there are so many of them, and each may need a long comparison.

Start with the plain way. Try every pair of lengths. Compare `nums1` with the start of `nums2`, then `nums2` with the start of `nums3`. A part that is longer than the next one can't fit, so skip that comparison. Count the cut if either part fits.

The picture below runs this on `[5, 2, 5, 2, 5, 2]`. The grid has a cell for every cut. Watch the cut 2, 2, 2: both rules hold there, and it still adds one.

<figure data-figure="every-cut"></figure>

No cut is skipped, so the count is right. But 5,000 elements have about 12.5 million cuts. When all the elements are equal, no comparison stops early, and the total passes 10 billion. That is O(n³) time and O(1) space.

Cuts next to each other compare the same elements again. We want to reuse what was already read.

## Z-function for the first rule, shifted runs for the second

Each rule asks the same kind of question: starting from two places in the array, how far do the elements go on matching?

### The first rule: match against the start

`nums1` always begins at position 0, and `nums2` begins right after it. So if `nums2` starts at position `i`, `nums1` has `i` elements. It fits when the array read from `i` matches the array's own start for at least `i` elements, and `nums2` has at least `i` elements.

Call that match length `z[i]`. It depends only on `i`, so one number serves every cut where `nums2` starts there. Filling all of them in one pass is known as the Z-function.

The pass keeps the match that reaches furthest right, called the box. The box is a copy of the array's start. So a position inside it has a twin near the start, whose number is already known. Copy that number, but no further than the box's end. Compare new elements only past the box.

<figure data-figure="match-front"></figure>

### The second rule: one comparison per cut

Now fix the length of `nums2`, and call it `second`. `nums3` always starts `second` places after `nums2`. Move the start of `nums2` one place left, and the start of `nums3` moves left with it.

So the two places compared move together. If their elements match, the run of matches is one longer than it was one place to the right. If they differ, the run is 0. `nums2` fits when the run is at least `second`.

The picture below fills the same grid of cuts, one column for each length of `nums2`. Each column goes from the longest `nums1` to the shortest. Follow the second column: the run grows 1, 2, 3, with one comparison each time.

<figure data-figure="grow-runs"></figure>

### Why it is correct

Every cut has one cell, and each cell tests exactly the two rules. `z` answers the first and the run answers the second. The `or` between them counts a cut once, even when both hold.

Counting the two rules apart and adding them goes wrong. For `[1, 1, 1]` the only cut passes both, so the sum is 2, but the answer is 1.

The length check in the first rule matters too. In `[4, 6, 4, 6, 6, 4]`, `z[2]` is 2, so a `nums1` of 2 elements can fit. It still can't fit in a `nums2` of 1. Leaving the check out gives 4 instead of 3.

### Cost

Filling `z` is one pass, O(n). Then each of the O(n²) cuts costs one comparison and two checks, so the time is O(n²). Only `z` is stored, and the run is a single number, so the space is O(n).
