def unequal_triplets(nums: list[int]) -> int:
    n = len(nums)
    count = 0
    for i in range(n - 2):
        first = nums[i]
        for j in range(i + 1, n - 1):
            second = nums[j]
            for k in range(j + 1, n):
                third = nums[k]
                if first != second and first != third and second != third:
                    count += 1
    return count
