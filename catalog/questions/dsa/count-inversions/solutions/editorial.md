## Compare every pair

An inversion can join two values that are far apart, so checking neighbours is not enough.

The simplest way is to compare every pair of positions. Count the pairs where the earlier value is greater.

The picture below walks the first example, one pair at a time. The grid beside the array has a cell for every pair: the row is the earlier position, the column the later one. Watch how much of it has to be filled to find three inversions.

<figure data-figure="every-pair"></figure>

No pair is skipped, so the count is right. But 100,000 values make about 5 billion pairs. That is O(n²) time, which is too slow, and O(1) space. We need one comparison to settle many pairs.

## Merge sort with counting

Suppose the left half and the right half are each sorted already, and we merge them into one sorted row. The smaller of the two front values goes out first, again and again.

Now a right value goes out while left values are still waiting. It is smaller than the first one waiting. The left half is sorted, so it is smaller than all of them. They also all come before it in the array. So each waiting value makes one inversion with it, and one comparison counts them all.

The picture below merges two sorted halves. It stops at each jump, when a right value goes out ahead of left ones. Watch the green values: they are the inversions the jump adds.

<figure data-figure="one-merge"></figure>

Merging two halves of 4 takes at most 7 comparisons, and it settles all 16 pairs across the middle. On longer halves the saving grows.

### Where the sorted halves come from

They come from smaller merges. One value alone is a sorted run, a stretch of the array in order. Merge neighbouring runs to get runs of 2, then runs of 4, and so on. This is merge sort, and it counts while it merges.

The picture below runs it on the fourth example, one merge at a time. Watch the grid: each merge covers one block of pairs.

<figure data-figure="whole-sort"></figure>

### Why it's correct

Sorting a run changes the order inside it, and those pairs are already counted. It never moves a value across to another run. So a value in the left run still comes before every value in the right run, as it did in the array.

Any two positions start in different runs and end in the same one. They meet in exactly one merge, so each inversion is counted once.

Equal values need care. When the two fronts are equal, the left one must go out first. Otherwise the right one would jump it and count a pair that is not an inversion. On `nums = [2, 2, 1]` that mistake returns 3, but the answer is 2.

### Cost

The runs double in length each pass, so there are about log₂ n passes: 17 for 100,000 values. Each pass moves every value once. That is O(n log n) time. The merged row needs a second array, so it is O(n) space.

A descending array of 100,000 values has 4,999,950,000 inversions. That is more than a 32-bit integer holds, so keep the count in a 64-bit one.
