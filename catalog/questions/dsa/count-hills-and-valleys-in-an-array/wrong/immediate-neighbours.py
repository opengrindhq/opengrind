def count_hill_valley(nums: list[int]) -> int:
    # Wrong on purpose: compares each position only with its immediate neighbours, so a flat run never counts.
    count = 0
    for i in range(1, len(nums) - 1):
        left, here, right = nums[i - 1], nums[i], nums[i + 1]
        if (here > left and here > right) or (here < left and here < right):
            count += 1
    return count
