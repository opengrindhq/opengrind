def can_partition_k_subsets(nums: list[int], k: int) -> bool:
    total = sum(nums)
    if total % k:
        return False
    target = total // k
    n = len(nums)
    # sums[m]: the total of the numbers picked by the subset m.
    sums = [0] * (1 << n)
    for m in range(1, 1 << n):
        low = m & -m
        sums[m] = sums[m ^ low] + nums[low.bit_length() - 1]
    # reachable[m]: the numbers in m can be lined up so that no group ever runs past the target.
    reachable = [False] * (1 << n)
    reachable[0] = True
    for m in range(1 << n):
        if not reachable[m]:
            continue
        filled = sums[m] % target  # what the open group holds
        room = target - filled
        for i in range(n):
            if not (m >> i) & 1 and nums[i] <= room:
                reachable[m | (1 << i)] = True
    return reachable[(1 << n) - 1]
