def min_cost(nums: list[int], k: int) -> int:
    n = len(nums)
    # best[i]: cheapest cost of cutting the first i values. A piece starting at `start` is priced as it grows,
    # so each end position gets the cheapest cost of a cut that closes a piece there.
    best = [0] + [float("inf")] * n
    for start in range(n):
        counts = [0] * n
        repeated = 0  # occurrences in the piece whose value appears at least twice in it
        for end in range(start, n):
            v = nums[end]
            counts[v] += 1
            if counts[v] == 2:
                repeated += 2
            elif counts[v] > 2:
                repeated += 1
            cost = best[start] + k + repeated
            so_far = best[end + 1]
            if cost < so_far:
                best[end + 1] = cost
    return best[n]
