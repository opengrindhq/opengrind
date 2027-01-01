def count_partitions(nums: list[int]) -> int:
    total = sum(nums)
    left = 0
    count = 0
    # The last position is not a cut: nothing would be left on the right.
    for i in range(len(nums) - 1):
        moved = nums[i]  # the one number that crosses to the left part
        left += moved
        right = total - left
        difference = left - right
        if difference % 2 == 0:
            count += 1
    return count
