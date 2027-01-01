## Compare every two pair sums

Any two pairs in the list could match, and they can sit far apart. So looking at one pair tells us nothing on its own.

The simplest way is to work out every pair's sum, then compare every two of them. The first two that are equal settle it: the answer is `true`. If no two match, the answer is `false`.

The picture below walks the first example, `nums = [3, 1, 6, 2, 5, 9]`. Under each position is the sum of the pair that starts there. The grid beside the list has a cell for every two sums. Each step compares two and crosses the cell out when they differ.

<figure data-figure="every-pair"></figure>

It is correct, because no two sums are skipped. But each check settles only one cell. A list of 1,000 values has 999 sums and about 500,000 checks. That is O(n²) time, and O(n) space for the list of sums. It passes at this size, but we can settle many cells at once.

## Remember the sums already seen

Take the pair 2, 5 in the example. Its sum is 7. We don't need to compare 7 with each earlier sum in turn. We only need to know whether a 7 came before.

A set answers that in one lookup. Here it holds every sum passed so far.

Walk the list once. For each pair:

1. Work out its sum.
2. Look the sum up in the set. If it is there, return `true`.
3. If not, add the sum to the set and move on.

If the walk ends with no match, return `false`.

The picture below runs this on the same list. Watch the grid: a lookup that finds nothing crosses out a whole column, every check of this sum against an earlier one. At the last step, 2 + 5 makes 7, and the 7 from 1 + 6 is waiting in the set. The last pair is never read.

<figure data-figure="seen-sums"></figure>

A set that finds a value by its hash like this is called a hash set.

### Why nothing is missed

Two matching pairs have an earlier one and a later one. By the time we reach the later one, the earlier sum is already in the set. So the lookup must find it, however far apart they are. On `nums = [1, 2, 3, 4, 1]` the sums are 3, 5, 7 and 5. Comparing each sum only with the next one misses the two 5s.

The order matters: look up first, then add. A sum added first would find itself, and `nums = [1, 2]` would return `true` with only one pair.

Pairs that share a value count too. In `nums = [7, -3, 4, -3]`, the pairs -3, 4 and 4, -3 share the 4, and both make 1.

### Cost

A list of `n` values has `n - 1` pairs. Each sum is looked up once and added at most once. Both take constant time on average, so this is O(n) time. When no two sums match, the set ends up holding all of them, so it is O(n) space.
