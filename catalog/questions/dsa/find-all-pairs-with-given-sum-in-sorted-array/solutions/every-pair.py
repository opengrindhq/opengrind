def find_pairs_with_sum(nums: list[int], target: int) -> list[list[int]]:
    result = []
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            total = nums[i] + nums[j]
            if total == target:
                result.append([nums[i], nums[j]])
    return result
