## Try every triple

There may be no triple that hits the target. So we can't just look for one sum and stop. We need the smallest gap, and any triple might have it.

The simplest way is to add up every triple. For each sum, work out its gap: how far it is from the target, whichever side it falls on. Keep the sum with the smallest gap.

The picture below walks `nums = [4, -6, 9, 2, 1]` with `target = 8`. The grid has one cell for every triple: the row holds two values, the column a later third. Watch for a gap smaller than 1. None comes.

<figure data-figure="every-triple"></figure>

It is correct, because no triple is skipped. But each sum settles only one cell. A list of 500 values has about 20.7 million triples. That is O(n³) time and O(1) space. We need one sum to settle many triples.

## Sort, fix one value, and move two pointers

Sort the list, and a sum tells you which other triples can only be worse.

Fix one value. Put a pointer called left on the smallest value after it, and one called right on the largest. Add the three:

- **Below the target:** left already has the largest partner it can have. Any other partner gives a sum no higher, so no closer. Left is finished, so move it up.
- **Above the target:** right already has the smallest partner it can have. Any other partner gives a sum no lower, so no closer. Right is finished, so move it down.
- **On the target:** the gap is zero, and nothing beats that. Return the sum.

The first best is the sum of the first three sorted values, so there is always a real sum to beat. Compare each sum's gap with the best before moving. When the pointers meet, fix the next value. Walking two ends toward each other like this is called two pointers.

The picture below runs this on the same list. The chart shows each sum against the target, a green line, with the gap tinted blue. Watch a sum below the line cross out the rest of its row, and one above it the rest of its column for that fixed value. Brute force added ten triples; after the first best, this loop adds only six.

<figure data-figure="sweep"></figure>

### Why nothing is missed

A triple is crossed out only after we measure one on the same side of the target that is at least as close. That measured sum was compared with the best. So the smallest gap can't slip away.

Closeness needs the absolute difference. With `nums = [-9, -6, -2, -4]` and `target = 20`, every sum is below the target. Compare `total - target` with its sign, and the most negative one wins. That is the farthest sum, not the closest.

### Two places to stop too early

When left and right are neighbours, they still make a pair. And the fixed value must reach the third-last position, where one pair is left. The picture below shows both on `nums = [3, -100, 2, -90, 1]` with `target = 6`. Watch the last step.

<figure data-figure="last-triple"></figure>

Stop fixing values one place early and you return -85, not 6.

### Cost

Sorting takes O(n log n). Each fixed value then costs one sweep, where every step moves a pointer inward. With `n` fixed values that is O(n²) time, at most 124,251 sums for 500 values. The sorted copy of the list takes O(n) space.
