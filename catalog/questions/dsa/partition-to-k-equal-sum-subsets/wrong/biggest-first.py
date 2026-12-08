def can_partition_k_subsets(nums: list[int], k: int) -> bool:
    # Wrong on purpose: each number, largest first, goes into the group with the smallest sum so far.
    total = sum(nums)
    if total % k:
        return False
    target = total // k
    groups = [0] * k
    for x in sorted(nums, reverse=True):
        j = min(range(k), key=lambda g: groups[g])
        groups[j] += x
    return all(g == target for g in groups)
