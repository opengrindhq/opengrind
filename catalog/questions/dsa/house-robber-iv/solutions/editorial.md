## Try every set of houses

You must rob at least `k` houses, but the cheapest ones may stand next to each other. Taking one cheap house can block another.

The simplest way is to try every set of houses. Throw away a set with fewer than `k` houses, or with two neighbours. The biggest amount in each set that is left is its capability. Keep the smallest.

The picture below shows the sets that are left in the fourth example.

<figure data-figure="every-set"></figure>

This is correct, because no set is skipped. But each house can be in or out, so every extra house doubles the number of sets. Checking one set takes up to n steps. That is O(2ⁿ × n) time and O(n) space, which only works for a short row.

## Search the limit, then check greedily

Choosing houses with no target is hard. So name a limit first, and ask a smaller question: robbing only houses that hold at most this much, can we reach `k` houses?

That takes one walk from the left. Rob each house within the limit that you reach, and skip its neighbour. The picture below does this for three limits.

<figure data-figure="scan-limit"></figure>

Robbing the first house you can is always safe. It adds one to the count and blocks only the next house. Any later choice also adds one, but leaves less of the row. So this walk robs as many houses as the limit allows. Always taking the choice that is safe right now is called a greedy scan.

Now look at what one answer tells us. If a limit works, the same houses suit every bigger limit. If it is too small, every smaller limit is too small as well. So one check settles a whole side.

Keep `low` and `high`, with the answer always between them. Start at the smallest and largest amounts, and check the middle limit, `mid`.

- If `mid` works, no bigger limit can be the smallest. Move `high` onto `mid`, which may be the answer.
- If it doesn't, `mid` and everything below it are too small. Move `low` to `mid + 1`.

Stop when the two meet. Watch the crosses in the picture below.

<figure data-figure="halve-limits"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A limit is crossed out for one of two reasons. It is too small, or a smaller limit also works. The answer is neither, so it is never crossed out.

The search may check limits that no house holds, such as 6 here. It never ends on one. If no house holds exactly the limit, one dollar less allows the same houses.

### Three traps

- **Counting neighbours.** On `adjacent-ones-trap`, the two cheap houses touch. Counting both returns 1, but the answer is 9.
- **Taking the cheapest house first.** On `best-inside`, robbing the 1 blocks both houses with 2. That forces a 9, but the answer is 2.
- **A strict comparison.** A house that holds exactly the limit is allowed. On `example-2`, asking for less than `mid` returns 5, but the answer is 4.

### Cost

Each check walks the row once, so it takes O(n). The range halves each time, so a range of a billion needs about 30 checks. That is O(n log C) time, where C is the largest amount. We store only a few numbers, so it is O(1) space.
