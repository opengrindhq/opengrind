def ways_to_split_array(nums: list[int]) -> int:
    n = len(nums)
    count = 0
    # The last position is not a cut: nothing would be left on the right.
    for i in range(n - 1):
        left = 0
        for j in range(i + 1):
            left += nums[j]
        right = 0
        for j in range(i + 1, n):
            right += nums[j]
        if left >= right:
            count += 1
    return count
