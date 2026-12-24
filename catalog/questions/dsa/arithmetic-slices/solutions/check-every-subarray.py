def number_of_arithmetic_slices(nums: list[int]) -> int:
    n = len(nums)
    count = 0
    for start in range(n - 2):
        for end in range(start + 2, n):
            gap = nums[start + 1] - nums[start]
            same = True
            for k in range(start + 2, end + 1):
                step = nums[k] - nums[k - 1]
                if step != gap:
                    same = False
                    break
            if same:
                count += 1
    return count
