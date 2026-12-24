def number_of_arithmetic_slices(nums: list[int]) -> int:
    n = len(nums)
    count = 0
    for start in range(n - 2):
        gap = nums[start + 1] - nums[start]
        found = 0
        end = start + 2
        while end < n and nums[end] - nums[end - 1] == gap:
            found += 1  # nums[start..end] keeps the gap all the way
            end += 1
        count += found
    return count
