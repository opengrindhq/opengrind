def two_sum(nums: list[int], target: int) -> list[int]:
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            total = nums[i] + nums[j]
            if total == target:
                return [i, j]
    return []
