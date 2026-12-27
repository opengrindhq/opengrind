def count_triplets(nums: list[int]) -> int:
    n = len(nums)
    total = 0
    for i in range(n):
        for j in range(n):
            both = nums[i] & nums[j]
            for k in range(n):
                if (both & nums[k]) == 0:
                    total += 1
    return total
