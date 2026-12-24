## Check each position against the next k

Finding a repeated number is not enough here. The two copies must also be close, and a number may have many copies.

The simplest way is to compare every pair that is close enough. For each position `i`, look at the next `k` positions, stopping at the end of the list. If any holds the same number, the answer is `true`.

The picture below walks the fourth example, `nums = [6, 1, 4, 6, 8, 6]` with `k = 2`. The grid beside the list has a cell for every pair of positions. The row is the earlier position, the column the later one. Pairs marked "far" are more than 2 apart, so they never count. Each step compares one of the others.

<figure data-figure="next-k"></figure>

It is correct, because every pair within `k` is compared until one matches. But each comparison settles only one cell. With 100,000 numbers and `k` at 50,000, that is about 3.75 billion comparisons. The time is O(n × k), which is too slow. The space is O(1).

## Remember where each value last appeared

Stand at one position and look back. A number may have several earlier copies, but the last one is the nearest. If it is within `k`, we are done. If it is too far, every older copy is farther still.

So one question settles a position: where was the last copy of this number? A table from each number to its last position answers that in one lookup.

Walk the list once. At each position `i`:

1. Look up the number's last position.
2. If there is one, subtract it from `i`. If the gap is at most `k`, return `true`.
3. Otherwise write down `i` as the number's last position, over the old one.

If the walk ends without a match, return `false`.

The picture below runs this on the same list. A step without a match crosses out every close pair in its column. Watch the three 6s. The second is 3 away from the first, too far, so its position replaces the first one's. The third 6 then finds the second, 2 away.

<figure data-figure="last-copy"></figure>

A table that finds a value by its key like this is called a hash map.

### Why nothing is missed

Take any pair of equal numbers at most `k` apart. When the walk reaches the later one, the map holds that number's last position. That is the earlier one of the pair, or something even closer. Either way the gap is at most `k`, so the walk returns `true`, unless it already has.

Two near-misses break this:

- **Keeping the first position instead of the last.** On `nums = [7, 2, 3, 7, 7]` with `k = 1`, the last two 7s are neighbours. A map that still holds position 0 sees gaps of 3 and 4, and returns `false`.
- **Asking for a gap less than `k`.** On `nums = [9, 8, 9]` with `k = 2`, the 9s are exactly 2 apart. That pair counts, so the check is "at most".

### Cost

Each position takes one lookup and at most one write. Both take constant time on average, so this is O(n) time. The map can hold every number in the list, so it is O(n) space.

Another way keeps a set of only the last `k` numbers, and drops the oldest as it moves on. This is a sliding window. It takes the same O(n) time and holds at most `k` numbers.
