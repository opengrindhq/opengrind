def reduction_operations(nums: list[int]) -> int:
    # Make the moves exactly as the statement describes, one at a time.
    nums = list(nums)
    count = 0
    while True:
        largest = max(nums)
        if min(nums) == largest:
            return count
        i = nums.index(largest)
        next_largest = max(v for v in nums if v < largest)
        nums[i] = next_largest
        count += 1
