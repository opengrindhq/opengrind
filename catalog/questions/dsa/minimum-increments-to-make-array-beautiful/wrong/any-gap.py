def min_increment_operations(nums: list[int], k: int) -> int:
    # Wrong on purpose: an entry may build on the cheapest total of any earlier entry, not just the last three.
    n = len(nums)
    best = [0] * n
    for i in range(n):
        cost = max(0, k - nums[i])
        best[i] = cost if i <= 2 else cost + min(best[:i])
    return min(best[n - 3:])
