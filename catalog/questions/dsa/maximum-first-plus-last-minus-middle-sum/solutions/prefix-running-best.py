def best_ends_minus_middle(nums: list[int]) -> int:
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)
    best = -10**18
    best_start = -10**18
    for j, x in enumerate(nums):
        candidate = max(x, x - prefix[j] + best_start)
        best = max(best, candidate)
        best_start = max(best_start, x + prefix[j + 1])
    return best
