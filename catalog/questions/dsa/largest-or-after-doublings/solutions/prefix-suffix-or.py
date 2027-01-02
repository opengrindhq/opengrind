def maximum_or(nums: list[int], k: int) -> int:
    n = len(nums)
    # suffix[i] is the OR of nums[i:], so the OR of everything after index i is suffix[i + 1].
    suffix = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        suffix[i] = suffix[i + 1] | nums[i]
    best = 0
    # prefix is the OR of everything before index i.
    prefix = 0
    for i in range(n):
        after = suffix[i + 1]
        others = prefix | after
        doubled = nums[i] << k
        candidate = others | doubled
        best = max(best, candidate)
        prefix |= nums[i]
    return best
