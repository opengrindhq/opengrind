def count_rising_quadruplets(nums: list[int]) -> int:
    # Wrong on purpose: the left choices are counted below the second value, not the third.
    n = len(nums)
    total = 0
    for j in range(n):
        for k in range(j + 1, n):
            if nums[j] > nums[k]:
                left = sum(1 for i in range(j) if nums[i] < nums[j])
                right = sum(1 for l in range(k + 1, n) if nums[l] > nums[j])
                total += left * right
    return total
