def count_partitions(nums: list[int]) -> int:
    # Wrong on purpose: checks only the parity of the left sum.
    count = 0
    left = 0
    for i in range(len(nums) - 1):
        left += nums[i]
        if left % 2 == 0:
            count += 1
    return count
