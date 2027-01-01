def count_rising_quadruplets(nums: list[int]) -> int:
    # Try every group of four positions and check the pattern.
    n = len(nums)
    total = 0
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                for l in range(k + 1, n):
                    first, second, third, last = nums[i], nums[j], nums[k], nums[l]
                    if first < third < second < last:
                        total += 1
    return total
