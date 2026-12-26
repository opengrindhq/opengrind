def ways_to_split_array(nums: list[int]) -> int:
    total = sum(nums)
    left = 0
    count = 0
    # The last position is not a cut: nothing would be left on the right.
    for i in range(len(nums) - 1):
        x = nums[i]  # the one number that crosses to the left part
        left += x
        right = total - left
        if left >= right:
            count += 1
    return count
