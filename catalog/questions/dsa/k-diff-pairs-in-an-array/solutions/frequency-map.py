def find_pairs(nums: list[int], k: int) -> int:
    counts: dict[int, int] = {}
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
    if k == 0:
        # Two equal values make a pair, so only the values that appear twice count.
        return sum(1 for c in counts.values() if c > 1)
    return sum(1 for x in counts if x + k in counts)
