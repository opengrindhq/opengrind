def count_pairs(nums, low, high):
    # Wrong on purpose: the upper bound is exclusive, so an XOR equal to high is missed.
    n = len(nums)
    count = 0
    for i in range(n):
        for j in range(i + 1, n):
            if low <= nums[i] ^ nums[j] < high:
                count += 1
    return count
