def find_maximum_score(nums: list[int]) -> int:
    total = 0
    best = 0
    for k in range(len(nums) - 1):
        best = max(best, nums[k])
        total += best
    return total
