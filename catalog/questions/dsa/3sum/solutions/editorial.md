## Check every triple

Three values must sum to zero, and they can sit anywhere in the list. The same three values may also turn up at several positions, but the answer lists them once.

The simplest way is to add up every triple. Keep the ones that make zero, each in sorted order. Then equal sets look the same, and a set of sets keeps one copy.

The picture below walks `nums = [1, 4, -3, 2, -3]`. The grid has one cell for every triple: the row holds two values, the column a later third. Each label gives the positions first, then the values. Watch the two green cells. They use different -3s, but they are the same set.

<figure data-figure="every-triple"></figure>

It is correct, because no triple is skipped. But each sum settles only one cell. With 3,000 values there are about 4.5 billion triples. That is O(n³) time, which is far too slow. We need one sum to settle many triples.

## Sort, then sweep with two pointers

Sort the list, and a sum that misses tells you which way it missed.

Fix one value. Put a pointer called left on the smallest value after it, and one called right on the largest. Add the three:

- **Too small:** left already has the largest partner there is. No other partner can help it, so move the left pointer to the next larger value.
- **Too large:** right already has the smallest partner there is, so move the right pointer to the next smaller value.
- **Zero:** record the set and move both pointers in.

When the pointers meet, fix the next value. Walking two ends toward each other like this is called two pointers.

The picture below runs this on the same list. The shaded block holds every triple of the fixed value, and the bracket holds the values still in play. Watch one sum cross out the rest of a row, or the rest of a column. Brute force added all ten triples; here four sums are enough.

<figure data-figure="sweep"></figure>

### Report each set once

Sorting also puts equal values side by side, so copies are easy to step past. There are two places to do it:

- **The fixed value.** If it equals the one before it, skip it. The earlier copy had all the same partners, and more.
- **The pointers.** After a set is found, move each pointer past every copy of the value it just used.

The picture below shows both on `[-1, -1, -1, 2, 2, 2]`. Nine of its triples hold the same set. One is recorded, and the others are crossed out.

<figure data-figure="repeats"></figure>

Without these skips, that list reports the same set three times.

### Why nothing is missed

A pointer moves past a value only when no remaining partner could make zero with it, or when the set it makes is already recorded. So no new set is ever crossed out.

Finding one set doesn't finish the fixed value. In the picture below, the first -2 starts two sets. Stop at the first, and the second is lost. The first set also uses both -2s, which is allowed, since they sit at different positions.

<figure data-figure="two-sets"></figure>

### Cost

Sorting takes O(n log n). Each fixed value then costs one sweep, where every step moves a pointer inward, so a sweep is at most `n` steps. With `n` fixed values that is O(n²) time, about 4.5 million sums for 3,000 values. The sorted copy of the list takes O(n) space, besides the answer.
