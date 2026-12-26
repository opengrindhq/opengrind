def count_pairs(nums: list[int], target: int) -> int:
    # Wrong on purpose: counts sums equal to the target as well, so the comparison is too loose.
    count = 0
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            pair_sum = nums[i] + nums[j]
            if pair_sum <= target:
                count += 1
    return count
