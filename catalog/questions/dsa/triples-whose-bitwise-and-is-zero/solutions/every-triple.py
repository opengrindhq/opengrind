def count_triplets(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    for i in range(n):
        for j in range(n):
            for k in range(n):
                if (nums[i] & nums[j] & nums[k]) == 0:
                    total += 1
    return total
