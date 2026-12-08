def maximum_total_cost(nums: list[int]) -> int:
    n = len(nums)
    best = [-10 ** 30] * (n + 1)  # best[i]: largest total for the first i elements
    best[0] = 0
    for start in range(n):
        cost = 0
        for end in range(start, n):
            sign = 1 if (end - start) % 2 == 0 else -1
            cost += sign * nums[end]
            best[end + 1] = max(best[end + 1], best[start] + cost)
    return best[n]
