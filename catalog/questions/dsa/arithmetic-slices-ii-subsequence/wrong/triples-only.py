def number_of_arithmetic_slices(nums: list[int]) -> int:
    # Wrong on purpose: only slices of exactly three values are counted, so longer ones are missed.
    n = len(nums)
    count = 0
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                if nums[j] - nums[i] == nums[k] - nums[j]:
                    count += 1
    return count
