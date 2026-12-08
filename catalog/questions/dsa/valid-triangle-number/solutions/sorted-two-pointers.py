def triangle_number(nums: list[int]) -> int:
    nums = sorted(nums)
    count = 0
    for k in range(len(nums) - 1, 1, -1):
        i, j = 0, k - 1
        while i < j:
            if nums[i] + nums[j] > nums[k]:
                # Every position from i up to j - 1 also reaches past nums[k] together with j.
                count += j - i
                j -= 1
            else:
                i += 1
    return count
