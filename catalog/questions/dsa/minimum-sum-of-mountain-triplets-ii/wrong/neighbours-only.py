def minimum_sum(nums: list[int]) -> int:
    # Wrong on purpose: only the two immediate neighbours of each middle are tried as partners.
    best = -1
    for j in range(1, len(nums) - 1):
        if nums[j - 1] < nums[j] and nums[j + 1] < nums[j]:
            total = nums[j - 1] + nums[j] + nums[j + 1]
            if best == -1 or total < best:
                best = total
    return best
