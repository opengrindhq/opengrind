## Try every triple

The answer can be in the billions. So the hard part is counting triples without visiting each one.

The simplest way does visit each one. Pick positions `i < j < k`, add the three values, and count the sum when it is below the target.

The picture below walks `nums = [4, -1, 2, 0, 5]` with `target = 4`. The grid has one cell for every triple: the row holds two values, the column a later third. Watch how few cells turn green.

<figure data-figure="every-triple"></figure>

It is correct, because no triple is skipped. But each sum settles only one cell. A list of 3,500 values has about 7.1 billion triples. That is O(n³) time and O(1) space. We need one sum to settle many triples.

## Sort, fix one value, and move two pointers

Sort the list, and one sum below the target proves that others are below it too.

Sorting is safe here. It moves the values, but every group of three is still there, so the count is the same.

Fix one value. Put a pointer called left on the smallest value after it, and one called right on the largest. A partner is a value that left or right can still be paired with. Add the three values:

- **Below the target:** right is the largest partner left has. Swap in any smaller partner and the sum gets no higher, so it is below too. Left has `right - left` partners, so count that many triples at once. Left is finished, so move it up.
- **Not below the target:** left is the smallest partner right has. Any other partner gives a sum no lower, so none of them counts. Right is finished, so move it down.

One trip of left and right toward each other, until they meet, is a sweep. Then fix the next value and sweep again. Moving two ends inward like this is called two pointers.

The picture below runs this on the same list, now sorted. Watch the second sum: it turns two cells green, and one of them is never added. A sum that is not below the target crosses out the rest of its column for that fixed value: those sums are no lower. Brute force added ten triples; here six sums settle all ten.

<figure data-figure="sweep"></figure>

### Why the count is exact

Each move finishes one value, and only after all its remaining triples are counted or ruled out. A finished value is never paired again under the same fixed value. So no triple is missed, and none is counted twice.

### Two ways to miscount

**Adding one per step.** A sum below the target stands for every partner left has, not only the one at right. On the first example, adding one returns 1, not 2. The test `edge-target-at-floor` catches it too.

**Counting a sum equal to the target.** The first sum in the picture is exactly 4, and it must not count. The test `edge-all-equal-no-count` has only such sums, so its answer is 0.

### Cost

Sorting takes O(n log n). Each fixed value then costs one sweep, and every step of it moves a pointer inward. With `n` fixed values that is O(n²) time, about 6.1 million sums for 3,500 values. Beyond the sort, only a few numbers are stored, so the extra space is O(1).

Use a 64-bit count in C++ and Java. With 3,500 zeros and a target of 1, every triple counts, and 7.1 billion does not fit in 32 bits.
