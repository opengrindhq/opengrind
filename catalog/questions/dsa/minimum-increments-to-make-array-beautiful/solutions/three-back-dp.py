def min_increment_operations(nums: list[int], k: int) -> int:
    n = len(nums)
    # best[i]: the least cost when entry i is raised to k and every run of three ending before it is already
    # covered. Raising an entry to exactly k is the cheapest way to make it count.
    best = [0] * n
    for i in range(n):
        cost = max(0, k - nums[i])
        if i <= 2:
            best[i] = cost  # no earlier raise is needed: the entries before i are too few to form a run
        else:
            best[i] = cost + min(best[i - 3], best[i - 2], best[i - 1])
    # The last raised entry has to sit in one of the last three positions.
    return min(best[n - 3:])
