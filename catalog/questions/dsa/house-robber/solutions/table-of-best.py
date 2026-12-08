def rob(nums: list[int]) -> int:
    best = [0] * (len(nums) + 1)
    for i, money in enumerate(nums):
        two_back = best[i - 1] if i > 0 else 0
        best[i + 1] = max(best[i], two_back + money)
    return best[-1]
