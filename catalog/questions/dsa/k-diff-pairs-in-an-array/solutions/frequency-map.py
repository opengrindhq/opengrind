def find_pairs(nums: list[int], k: int) -> int:
    counts: dict[int, int] = {}
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
    pairs = 0
    for value, count in counts.items():
        if k == 0:
            # The partner is the same value, so it has to appear twice.
            if count > 1:
                pairs += 1
        else:
            partner = value + k
            if partner in counts:
                pairs += 1
    return pairs
