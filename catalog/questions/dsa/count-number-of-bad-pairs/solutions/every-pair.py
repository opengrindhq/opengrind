def count_bad_pairs(nums: list[int]) -> int:
    total = 0
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            if j - i != nums[j] - nums[i]:
                total += 1
    return total
