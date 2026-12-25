def count_pairs(nums: list[int], k: int) -> int:
    # Wrong on purpose: tests the gap between the two positions instead of their product.
    count = 0
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            gap = j - i
            remainder = gap % k
            passes = nums[i] == nums[j] and remainder == 0
            if passes:
                count += 1
    return count
