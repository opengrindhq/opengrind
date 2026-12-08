def min_cost(nums: list[int], k: int) -> int:
    # Wrong on purpose: a value that repeats adds 2 to the piece, however many times it appears.
    n = len(nums)
    best = [0] + [1 << 62] * n
    for start in range(n):
        counts = [0] * n
        repeated = 0
        for end in range(start, n):
            v = nums[end]
            counts[v] += 1
            if counts[v] == 2:
                repeated += 2
            cost = best[start] + k + repeated
            if cost < best[end + 1]:
                best[end + 1] = cost
    return best[n]
