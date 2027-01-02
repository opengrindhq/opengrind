def maximum_total_cost(nums: list[int]) -> int:
    n = len(nums)
    best = [float("-inf")] * (n + 1)  # best[i]: largest total for the first i elements
    best[0] = 0
    for start in range(n):
        before = best[start]
        cost = 0
        for end in range(start, n):
            place = end - start
            cost += nums[end] if place % 2 == 0 else -nums[end]
            total = before + cost
            taken = end + 1
            old = best[taken]
            best[taken] = max(old, total)
    return best[n]
