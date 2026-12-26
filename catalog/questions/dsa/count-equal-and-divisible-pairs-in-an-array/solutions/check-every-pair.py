def count_pairs(nums: list[int], k: int) -> int:
    count = 0
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            product = i * j
            remainder = product % k
            passes = nums[i] == nums[j] and remainder == 0
            if passes:
                count += 1
    return count
