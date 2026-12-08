def triangle_number(nums: list[int]) -> int:
    # Wrong on purpose: a sum equal to the longest side is counted as a triangle.
    nums = sorted(nums)
    count = 0
    for k in range(len(nums) - 1, 1, -1):
        i, j = 0, k - 1
        while i < j:
            if nums[i] + nums[j] >= nums[k]:
                count += j - i
                j -= 1
            else:
                i += 1
    return count
